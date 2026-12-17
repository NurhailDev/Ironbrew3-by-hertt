// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class FunctionDeclarationStatement : MinIr
{
    public FunctionDeclarationStatementSyntax FunctionDeclarationStatementSyntax;

    public FunctionDeclarationStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        FunctionDeclarationStatementSyntax = (FunctionDeclarationStatementSyntax)statement.SyntaxNode;
    }
}
