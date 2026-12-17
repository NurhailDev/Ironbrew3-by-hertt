// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class GenericForGeneration
{
    public static MinAst GenerateGenericForStatement(AstBlock currentBlock, GenericForStatementSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var numericFor = new GenericForStatement(currentBlock, newAST);

        newAST.StatementIR = numericFor;
        
        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}