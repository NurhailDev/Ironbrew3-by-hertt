// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class RepeatStatement : MinIr
{
    public RepeatUntilStatementSyntax RepeatStatementSyntax;
    public ExpressionSyntax ConditionSyntax;
    public StatementListSyntax RepeatStatementBody;
    public int TrueBranchIndex;
    public int FalseBranchIndex;

    public RepeatStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        RepeatStatementSyntax = (RepeatUntilStatementSyntax)statement.Statement;
        ConditionSyntax = RepeatStatementSyntax.Condition;
        RepeatStatementBody = RepeatStatementSyntax.Body;
    }
    
}