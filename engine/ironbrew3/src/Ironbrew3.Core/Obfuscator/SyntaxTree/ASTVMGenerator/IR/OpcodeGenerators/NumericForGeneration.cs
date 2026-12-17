// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class NumericForGeneration
{
    public static MinAst GenerateNumericForStatement(AstBlock currentBlock, NumericForStatementSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var numericFor = new NumericForStatement(currentBlock, newAST);

        newAST.StatementIR = numericFor;
        
        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}