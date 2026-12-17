// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class LocalVariableGeneration
{
    public static MinAst GenerateLocalVariable(AstBlock currentBlock, LocalVariableDeclarationStatementSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var localVariable = new LocalVariableStatement(currentBlock, newAST);
        newAST.StatementIR = localVariable;
        
        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}