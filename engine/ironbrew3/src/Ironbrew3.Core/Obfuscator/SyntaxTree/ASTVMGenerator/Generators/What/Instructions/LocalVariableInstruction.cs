// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private StatementSyntax[] BuildLocalVariable(MinAst ins)
    {
        var lvd = (LocalVariableDeclarationStatementSyntax)ins.Statement;
        if (lvd.EqualsValues == null)
            return [];

        var nameStr = string.Join(", ", lvd.Names.Select(n => n.IdentifierName.ToString()));
        var valStr  = lvd.EqualsValues.Values.ToString();
        return [ParseStatement($"{nameStr} = {valStr};")];
    }
}