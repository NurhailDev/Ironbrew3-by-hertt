// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class ElseGeneration
{
    public static MinAst GenerateElseSelection(AstBlock currentBlock, ElseClauseSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var elseStatementIR = new ElseStatement(currentBlock, newAST);

        newAST.StatementIR = elseStatementIR;
        
        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}