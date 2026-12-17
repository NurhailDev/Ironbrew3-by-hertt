// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class IfStatement : MinIr
{
    public IfStatementSyntax IfStatementSyntax;
    public ExpressionSyntax ConditionSyntax;
    public StatementListSyntax IfStatementBody;
    public int TrueBranchIndex;
    public int FalseBranchIndex;

    public IfStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        IfStatementSyntax = (IfStatementSyntax)statement.Statement;
        ConditionSyntax = IfStatementSyntax.Condition;
        IfStatementBody = IfStatementSyntax.Body;
    }
}