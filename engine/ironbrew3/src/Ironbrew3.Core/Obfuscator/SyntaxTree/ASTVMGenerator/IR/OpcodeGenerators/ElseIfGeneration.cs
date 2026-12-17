// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class ElseIfGeneration
{
    public static MinAst GenerateElseIfSelection(AstBlock currentBlock, ElseIfClauseSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var elseIfStatementIR = new ElseIfStatement(currentBlock, newAST);

        newAST.StatementIR = elseIfStatementIR;
        
        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}