// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
global using NUnit.Framework;

global using Ironbrew3.Core;
global using Version = Ironbrew3.Core.Obfuscator.Version;

using System.Diagnostics;
using System.Text.RegularExpressions;

// ReSharper disable InconsistentNaming

public static class Constants
{
    public const Version ACTIVE_VERSION = Version.Free;
    public static readonly ConsoleColor DEFAULT_COLOR = Console.ForegroundColor;
}

public partial class Testing
{
    public static (bool, string) TestFile(string fileName, int max = 1)
    {
        if (!Directory.Exists("Failed"))
            Directory.CreateDirectory("Failed");
        if (!Directory.Exists("tests"))
        {
            Console.WriteLine("Don't forget to create input.lua in the tests/ directory for testing!");
            Directory.CreateDirectory("tests");
            if (!Directory.Exists("tests/free"))
            {
                Directory.CreateDirectory("tests/free");
            }
        }

        try
        {
            var shortName = FileNamePattern().Replace(fileName, "");

            Console.WriteLine($"< Obfuscating File: {shortName} >");
            var source = File.ReadAllText(fileName);
            var obfuscatedResult = IB3.Obfuscate(source, Constants.ACTIVE_VERSION);

            if (!obfuscatedResult.Item1)
                return (false, "File failed to obfuscate (TestFile.ACTIVE_VERSION)");
            
            File.WriteAllText("runner.lua", obfuscatedResult.Item2);
            
            var processInfo = new ProcessStartInfo
            {
                FileName = "luau",
                Arguments = "runner.lua",
                RedirectStandardOutput = false,
                RedirectStandardError = true
            };

            var process = new Process
            {
                StartInfo = processInfo
            };

            var failed = false;
            process.ErrorDataReceived += (s, d) =>
            {
                failed = true;
            };
            
            process.Start();
            process.WaitForExit(5000);

            var errOut = process.StandardError.ReadToEnd();
            if (!process.HasExited || failed || errOut != "")
            {
                process.Close();
                Console.WriteLine($"ERROR: {errOut}");
                
                File.WriteAllText($"Failed/{shortName}", obfuscatedResult.Item2);
                
                IB3.OutputInstructions(source);
                
                return (false, $"Test file errored, created copy called Failed/{shortName}");
            }
            
            
            Console.WriteLine("File ran without errors!");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("< TEST PASSED >");
            Console.ForegroundColor = Constants.DEFAULT_COLOR;
        }
        catch (Exception exception)
        {
            if (exception.StackTrace!.Contains("Win32.SafeHandles"))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("< TEST SKIPPED >");
                Console.ForegroundColor = Constants.DEFAULT_COLOR;
                return (false, "Test infinitely yielded");
            }
            
            return (false, $"Uncaught exception {exception.StackTrace}: {exception.Message}");
        }
        
        return (true, "");
    }

    public static string Format(string directory, string input) => $"{directory}{input}.lua";

    [GeneratedRegex(@"Tests\\\w+\\")]
    private static partial Regex FileNamePattern();
}

// The conformance tests use forks of the Luau conformance tests based on Lua 5.x tests from PUC Lua
// The staging tests use the staging tests from Fiu, a Luau bytecode interpreter 

/*
MIT License

Copyright (c) 2019-2022 Roblox Corporation
Copyright (c) 1994–2019 Lua.org, PUC-Rio.

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies
of the Software, and to permit persons to whom the Software is furnished to do
so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE. 
*/

/*
Copyright © 1994–2019 Lua.org, PUC-Rio.

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies
of the Software, and to permit persons to whom the Software is furnished to do
so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE. 
*/

/* 
MIT License

Copyright (c) 2022 James Napora
Copyright (c) 2019-2022 Roblox Corporation
Copyright (c) 1994–2019 Lua.org, PUC-Rio.

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies
of the Software, and to permit persons to whom the Software is furnished to do
so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE. 
*/