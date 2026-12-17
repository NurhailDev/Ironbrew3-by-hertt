// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class WhileGeneration
{
    public static void GenerateWhileSelection(AstBlock block, WhileStatementSyntax whileStatementSyntax)
    {
        var newAST = new MinAst(block, whileStatementSyntax);
        var whileStatementIR = new WhileStatement(block, newAST);


        newAST.StatementIR = whileStatementIR;
        
        block.IRFormat.Add(newAST);
    }
}