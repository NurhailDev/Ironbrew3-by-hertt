// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;

public class RepeatGeneration
{
    public static void GenerateRepeatSelection(AstBlock block, RepeatUntilStatementSyntax whileStatementSyntax)
    {
        var newAST = new MinAst(block, whileStatementSyntax);
        var whileStatementIR = new RepeatStatement(block, newAST);


        newAST.StatementIR = whileStatementIR;
        
        block.IRFormat.Add(newAST);
    }
}