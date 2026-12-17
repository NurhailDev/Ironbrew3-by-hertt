// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class WhileStatement : MinIr
{

    public WhileStatementSyntax WhileStatementSyntax;
    public ExpressionSyntax ConditionSyntax;
    public StatementListSyntax WhileStatementBody;
    public int TrueBranchIndex;
    public int FalseBranchIndex;

    public WhileStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        WhileStatementSyntax = (WhileStatementSyntax)statement.Statement;
        ConditionSyntax = WhileStatementSyntax.Condition;
        WhileStatementBody = WhileStatementSyntax.Body;
    }
    
}