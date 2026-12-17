// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class IfGeneration
{
    public static MinAst GenerateIfSelection(AstBlock currentBlock, IfStatementSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var ifStatementIR = new IfStatement(currentBlock, newAST);

        newAST.StatementIR = ifStatementIR;
        
        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}