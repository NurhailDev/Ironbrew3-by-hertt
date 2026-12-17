// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class GenericForStatement : MinIr
{
    public SeparatedSyntaxList<ExpressionSyntax> ExpressionList;
    public SeparatedSyntaxList<TypedIdentifierNameSyntax> IdentifierList;
    public StatementListSyntax Body;

    public GenericForStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        var genericForSyntax = (GenericForStatementSyntax)statement.Statement;

        ExpressionList = genericForSyntax.Expressions;
        IdentifierList = genericForSyntax.Identifiers;
        Body = genericForSyntax.Body;
    }
}