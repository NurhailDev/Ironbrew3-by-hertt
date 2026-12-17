// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;

public class JumpHelpers
{
    public static bool CanStatementJump(MinAst statement)
    {
        if (statement.StatementOpcode is StatementOpcode.IfStatement or StatementOpcode.ElseIfStatement or StatementOpcode.ElseStatement
            or StatementOpcode.WhileStatement
            or StatementOpcode.RepeatStatement
            or StatementOpcode.NumericalForStatement or StatementOpcode.GenericForStatement)
            return true;
        
        return false;
    }
    
    public static int FindIfJumpTarget(MinAst statement)
    {
        // if the statement is an if statement, check if the target is in the body of the if statement
        if (statement.StatementOpcode is StatementOpcode.IfStatement)
        {
            // find next ElseIf Statement or Else Statement
            var ifStatement = (IfStatement)statement.StatementIR;
            var currentStatement = ifStatement;
            
                    // find the else statement index in root irFormat
                    var elseStatement = ((IfStatementSyntax)(ifStatement.Statement.Statement)).ElseClause;
                    for (var i = ifStatement.Statement.Index; i < statement.Root.IRFormat.Count; i++)
                    {
                        var current = statement.Root.IRFormat[i];
                        if (current.Statement == ifStatement.IfStatementSyntax)
                            return current.Index;
                    }

        }
        
        return 0;
    }
    
    public static int FindElseIfJumpTarget(MinAst statement)
    {
        if (statement.StatementOpcode is StatementOpcode.ElseIfStatement)
        {
            var elseIfStatement = (ElseIfStatement)statement.StatementIR;
            var currentStatement = elseIfStatement;
            
            for (var i = statement.Index; i < statement.Root.IRFormat.Count; i++)
            {
                var current = statement.Root.IRFormat[i];
                if (currentStatement.ConnectedIfStatement.Statement == current.Statement)
                    return current.Index;
                
            }
            
            
        }
        
        return 0;
    }
}