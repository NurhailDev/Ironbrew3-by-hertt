// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 

using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class ElseIfStatement : MinIr
{
    public MinAst ConnectedIfStatement;
    public ExpressionSyntax ConditionSyntax;
    public ElseIfClauseSyntax ElseIfStatementSyntax;
    public StatementListSyntax ElseIfStatementBody;
    public int TrueBranchIndex;
    public int FalseBranchIndex;

    public ElseIfStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        ElseIfStatementSyntax = (ElseIfClauseSyntax)statement.SyntaxNode;
        ConditionSyntax = ElseIfStatementSyntax.Condition;
        ElseIfStatementBody = ElseIfStatementSyntax.Body;
        
        for (var i = 0; i < statement.Index; i++)
        {
            var current = root.IRFormat[i];
            if (current.StatementIR is IfStatement ifIR
                && ifIR.IfStatementSyntax == statement.Statement)
            {
                ConnectedIfStatement = current;
                break;
            }
        }
    }
}