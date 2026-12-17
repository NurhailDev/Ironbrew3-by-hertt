// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class ExpressionGeneration
{
    public static MinAst GenerateExpressionStatement(AstBlock currentBlock, Loretta.CodeAnalysis.Lua.Syntax.ExpressionStatementSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var expressionStatement = new IR.Statements.ExpressionStatement(currentBlock, newAST);
        newAST.StatementIR = expressionStatement;
        
        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}