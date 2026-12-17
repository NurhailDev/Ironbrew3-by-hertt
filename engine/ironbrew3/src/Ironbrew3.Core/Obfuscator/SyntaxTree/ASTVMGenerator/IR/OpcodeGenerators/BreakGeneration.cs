// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class BreakGeneration
{
    public static MinAst GenerateBreakStatement(AstBlock currentBlock, BreakStatementSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var breakStmt = new BreakStatement(currentBlock, newAST);
        newAST.StatementIR = breakStmt;

        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}
