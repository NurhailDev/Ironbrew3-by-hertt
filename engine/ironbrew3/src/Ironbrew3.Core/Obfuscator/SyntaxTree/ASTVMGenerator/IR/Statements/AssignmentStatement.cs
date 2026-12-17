// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 

using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class AssignmentStatement : MinIr
{

    public AssignmentStatementSyntax AssignmentStatementSyntax;
    
    public AssignmentStatement(AstBlock parentBlock, MinAst associatedAST) : base(parentBlock, associatedAST)
    {
        AssignmentStatementSyntax = (AssignmentStatementSyntax)associatedAST.Statement;
    }
}