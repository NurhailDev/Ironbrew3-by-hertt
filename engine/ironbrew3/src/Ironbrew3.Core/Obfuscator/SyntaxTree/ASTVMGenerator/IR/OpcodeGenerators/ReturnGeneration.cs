// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class ReturnGeneration
{
    public static MinAst GenerateReturnStatement(AstBlock currentBlock, ReturnStatementSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var returnStmt = new ReturnStatement(currentBlock, newAST);
        newAST.StatementIR = returnStmt;

        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}
