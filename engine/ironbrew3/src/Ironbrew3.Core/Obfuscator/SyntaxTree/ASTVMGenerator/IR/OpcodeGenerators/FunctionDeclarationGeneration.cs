// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class FunctionDeclarationGeneration
{
    public static MinAst GenerateFunctionDeclaration(AstBlock currentBlock, FunctionDeclarationStatementSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var functionDecl = new FunctionDeclarationStatement(currentBlock, newAST);
        newAST.StatementIR = functionDecl;

        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}
