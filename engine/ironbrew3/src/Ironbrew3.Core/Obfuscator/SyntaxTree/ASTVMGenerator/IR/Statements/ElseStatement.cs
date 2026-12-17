// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 

using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class ElseStatement : MinIr
{
    
    public MinAst ConnectedIfStatement;
    public ElseClauseSyntax ElseStatementSyntax;
    public StatementListSyntax ElseStatementBody;
    public int TrueBranchIndex;
    public int FalseBranchIndex;

    public ElseStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        ElseStatementSyntax = (ElseClauseSyntax)statement.SyntaxNode;
        ElseStatementBody = ElseStatementSyntax.ElseBody;
        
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