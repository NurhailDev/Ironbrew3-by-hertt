// This file is a part of the IronBrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming
//#define TESTING_COMPILER

using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Ironbrew3.Core.BytecodeLibrary;
using Ironbrew3.Core.Compilation;
using IronBrew3.Core.Obfuscator.Builders;
using Ironbrew3.Core.Obfuscator.Builders.Free;
using Ironbrew3.Core.Obfuscator.IR;
using Ironbrew3.Core.Obfuscator.Rebuilding;

using Ironbrew3.Core.Obfuscator.SyntaxTree;
using Ironbrew3.Core.Obfuscator.SyntaxTree.ScriptRewriters;
using Ironbrew3.Core.Obfuscator.SyntaxTree.NamingStrategies;
using Ironbrew3.Core.Obfuscator.SyntaxTree.ScriptRewriters.Security;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;
using Loretta.CodeAnalysis.Lua.Experimental;

using Version = Ironbrew3.Core.Obfuscator.Version;

namespace Ironbrew3.Core;

public static class IB3
{
    public static readonly bool IsRunningFromNUnit = AppDomain.CurrentDomain.GetAssemblies().Any(a => a.FullName!.ToLowerInvariant().StartsWith("nunit.framework"));
    private const string IB3_WATERMARK = "--obfuscated with ironbrew3:tm:\n";
    
    internal static void ShuffleList<T>(this IList<T> list)
    {
        for (var i = 0; i < list.Count; i++)
        {
            var j = RandomNumberGenerator.GetInt32(i, list.Count);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    internal static List<List<T>> SplitList<T>(this List<T> list, int chunkSize, bool offset = false)
    {
        var maxSize = chunkSize;
        
        if (chunkSize <= 0)
            throw new ArgumentException("chunkSize must be greater than 0.");

        var retVal = new List<List<T>>();
        var index = 0;
        var isOffset = false;
        while (index < list.Count)
        {
            var count = list.Count - index > chunkSize ? chunkSize : list.Count - index;
            retVal.Add(list.GetRange(index, count));

            index += chunkSize;

            if (isOffset)
            {
                chunkSize = maxSize;
                isOffset = false;
            }
            
            if (offset && RandomNumberGenerator.GetInt32(5) == 1)
            {
                chunkSize = RandomNumberGenerator.GetInt32(4) == 1 ? chunkSize - 1 : 1;
                isOffset = true;
            }
        }

        return retVal;
    }
    
    /// <summary>
    /// Returns the inner expression ignoring parentheses.
    /// </summary>
    /// <param name="node"></param>
    /// <returns></returns>
    internal static ExpressionSyntax GetInnerExpression(this ExpressionSyntax node)
    {
        do
        {
            if (node is ParenthesizedExpressionSyntax parenthesis)
                node = parenthesis.Expression;
        } while (node is ParenthesizedExpressionSyntax);

        return node;
    }

    static IB3()
    {
        // TODO: Source Generators
    }
    
    private static byte[] XorStr(int key, byte[] bytes)
    {
        var newBytes =  new byte[bytes.Length];
        for (var i = 0; i < bytes.Length; i++)
        {
            newBytes[i] = (byte)(bytes[i] ^ key);
        }

        //var strr = LuaEncoding.GetString(newBytes);
        return newBytes;
    }

    /// <summary>
    /// Western european (ISO) encoding.
    /// </summary>
    public static readonly Encoding LuaEncoding = Encoding.GetEncoding(28591);

    private static byte[] CompileLuau(string session, string source)
    {
        var isLinux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
        var envPath = Environment.GetEnvironmentVariable("IRONBREW3_LUAU_COMPILE");
        var luauFile = !string.IsNullOrWhiteSpace(envPath)
            ? envPath
            : isLinux ? "./Lua/luau-compile" : "luau-compile.exe";

        var sourceFile = $"t{session}-source.lua";
        var bytecodeFile = $"t{session}.luac";
        var compileFile = $"t{session}-compile.lua";

        try
        {
            File.WriteAllText(sourceFile, source);

            var psi = new ProcessStartInfo
            {
                FileName = luauFile,
                Arguments = $"--binary -g2 -O1 {sourceFile}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            using var process = Process.Start(psi)
                ?? throw new InvalidOperationException($"Failed to start Luau compiler at '{luauFile}'.");

            var stderrTask = process.StandardError.ReadToEndAsync();

            using (var file = File.Create(bytecodeFile))
            {
                process.StandardOutput.BaseStream.CopyTo(file);
            }

            process.WaitForExit();
            var stderr = stderrTask.GetAwaiter().GetResult();

            if (process.ExitCode != 0)
            {
                var detail = string.IsNullOrWhiteSpace(stderr) ? $"exit code {process.ExitCode}" : stderr.Trim();
                throw new InvalidOperationException($"Luau compiler error: {detail}");
            }

            var bytes = File.ReadAllBytes(bytecodeFile);
            if (bytes.Length == 0)
            {
                throw new InvalidOperationException("Luau compiler produced empty bytecode.");
            }

            return bytes;
        }
        finally
        {
#if !DEBUG
            if (File.Exists(bytecodeFile)) File.Delete(bytecodeFile);
            if (File.Exists(sourceFile)) File.Delete(sourceFile);
            if (File.Exists(compileFile)) File.Delete(compileFile);
#endif
        }
    }
    
    public static (bool, string) Obfuscate(string input, Version version, double id = 0)
    {
#if DEBUG
        Console.WriteLine("DEBUG!");
#endif

        var preprocessingTree = LuaSyntaxTree.ParseText(input, new LuaParseOptions(LuaSyntaxOptions.Luau));
        
        if (preprocessingTree.GetDiagnostics().FirstOrDefault(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) is { })
        {
            return (false, $"Syntax Error; {string.Join(",\n", preprocessingTree.GetDiagnostics().ToList())}");
        }
        
        /* Preprocessing for macros and artificial limits */
        var processedNode = Preprocessor.Process(preprocessingTree.GetRoot());
        
        var session = Guid.NewGuid().ToString().Replace("-", "");
#if DEBUG
        session = "debug";
#endif
        var source = processedNode.ToFullString();
        
        // NormalizeWhitespace().ToFullString()
        var bytecode = CompileLuau(session, source);
        
        /* Deserializing and rebuilding Luau modules */
        var luauModule = new Reader(new BinaryReader(new MemoryStream(bytecode))).ReadModule();
        luauModule.StringList.Add(LuaEncoding.GetString(XorStr(69, LuaEncoding.GetBytes("ID: " + id.ToString(CultureInfo.InvariantCulture)))));
        luauModule.PrototypeList[luauModule.EntryPoint].ConstantList.Add(new StringRef(luauModule.StringList.Count - 1));
#if DEBUG
        foreach (var proto in luauModule.PrototypeList)
        {
            Console.WriteLine(proto.ToString(luauModule, luauModule.EntryPoint == luauModule.PrototypeList.IndexOf(proto)));
        }
#endif
        var module = Rebuilder.Rebuild(luauModule); 
        
#if DEBUG
        Console.WriteLine("--------------------");
#endif

        /* Script building */
        SyntaxNode obfuscatedNode;
        
        switch (version)
        {
            case Version.Free:
            {
                var (success, script) = new FreeScriptBuilder().Build(module);

                if (success == false)
                    throw new Exception("Obfuscation failure!");

                obfuscatedNode = script;
                break;
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(version), version, null);
        }

        var obfuscatedBeautified = LuaSyntaxTree.Create((LuaSyntaxNode)obfuscatedNode.NormalizeWhitespace());
        var node = obfuscatedBeautified.Minify(CustomNamingStrategies.ShuffledNamingStrategy).GetRoot();
        
        
        return (true, FeatureFlag.IsEnabled(Feature.INCLUDE_WATERMARK) ? IB3_WATERMARK + node.ToFullString() : node.ToFullString());
    }
    
    public static void OutputInstructions(string input)
    {
        var sourceModule = Compiler.Compile(LuaSyntaxTree.ParseText(input));
        var module = Rebuilder.Rebuild(sourceModule); 
        
        Console.WriteLine(module.ToString());
    }
}
