// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class AssignmentGeneration
{
    public static MinAst GenerateAssignmentStatement(AstBlock currentBlock, Loretta.CodeAnalysis.Lua.Syntax.AssignmentStatementSyntax node)
    {
        var newAST = new MinAst(currentBlock, node);
        var assignment = new AssignmentStatement(currentBlock, newAST);
        newAST.StatementIR = assignment;
        
        currentBlock.IRFormat.Add(newAST);

        return newAST;
    }
}