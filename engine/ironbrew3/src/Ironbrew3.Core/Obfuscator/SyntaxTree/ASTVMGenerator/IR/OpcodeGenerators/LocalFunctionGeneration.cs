// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class LocalFunctionGeneration
{
    public static MinAst GenerateLocalFunction(AstBlock currentBlock, LocalFunctionDeclarationStatementSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var localFunction = new LocalFunctionStatement(currentBlock, newAST);
        newAST.StatementIR = localFunction;
        
        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}