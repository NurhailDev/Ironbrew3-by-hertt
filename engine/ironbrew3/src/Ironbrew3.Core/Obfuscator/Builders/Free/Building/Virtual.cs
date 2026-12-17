// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.IR;

using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Building;

internal abstract class Virtual : ICloneable
{
    public int Enum;

    public LuaSyntaxRewriter? OverrideRewriter;
    
    public abstract Opcode GetOpcode();
    
    public abstract StatementListSyntax GetVirtual();

    protected StatementListSyntax ReadList(string @virtual)
    {
        var parsed = SyntaxFactory.ParseCompilationUnit(@virtual);
            
        if (parsed.GetDiagnostics().FirstOrDefault(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error) is { } syntaxError)
            throw new Exception($"FATAL: [{syntaxError.Location}] {syntaxError.GetMessage()} \n\n {@virtual}");

        if (OverrideRewriter is { })
            return (StatementListSyntax)OverrideRewriter.Visit(parsed.Statements);
        
        return parsed.Statements;
    }

    public object Clone() => MemberwiseClone();
}

internal class CustomVirtual : Virtual
{
    private readonly StatementListSyntax _statements;
    public CustomVirtual() { }
    
    public CustomVirtual(int @enum, string code)
    {
        _statements = ReadList(code);
        Enum = @enum;
    }
        
    public override Opcode GetOpcode() => Opcode.CUSTOM;

    public override StatementListSyntax GetVirtual() => _statements;
}