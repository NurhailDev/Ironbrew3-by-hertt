// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

// ReSharper disable once CheckNamespace
namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private StatementSyntax BuildEnvironmentGuard()
    {
        // lol maybe for inner obfuscations?
        return ParseStatement(
            "if debug and debug.gethook and debug.gethook() ~= nil then " +
            "error(\"vm halt\") end;");
    }
}
