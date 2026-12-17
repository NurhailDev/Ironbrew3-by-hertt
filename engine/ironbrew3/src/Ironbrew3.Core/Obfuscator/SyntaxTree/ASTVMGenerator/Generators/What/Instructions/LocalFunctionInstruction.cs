// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private StatementSyntax[] BuildLocalFunction(MinAst ins)
    {
        var lfd = (LocalFunctionDeclarationStatementSyntax)ins.Statement;
        var anonFunc = AnonymousFunctionExpression(lfd.Parameters, lfd.Body);
        var assignment = AssignmentStatement(
            SingletonSeparatedList<PrefixExpressionSyntax>(
                IdentifierName(lfd.Name.ToString())),
            EqualsValuesClause(SingletonSeparatedList<ExpressionSyntax>(anonFunc)));
        return [assignment];
    }
}