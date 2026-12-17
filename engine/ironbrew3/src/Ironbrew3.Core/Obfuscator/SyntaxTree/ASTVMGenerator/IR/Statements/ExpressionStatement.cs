// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class ExpressionStatement : MinIr
{
    public ExpressionStatementSyntax ExpressionStatementSyntax;
    
    public ExpressionStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        ExpressionStatementSyntax = (ExpressionStatementSyntax)statement.SyntaxNode;
    }
}