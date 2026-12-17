// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class ReturnStatement : MinIr
{
    public ReturnStatementSyntax ReturnStatementSyntax;

    public ReturnStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        ReturnStatementSyntax = (ReturnStatementSyntax)statement.SyntaxNode;
    }
}
