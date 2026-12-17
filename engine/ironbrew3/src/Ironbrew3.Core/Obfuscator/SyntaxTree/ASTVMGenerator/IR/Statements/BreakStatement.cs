// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class BreakStatement : MinIr
{
    public BreakStatementSyntax BreakStatementSyntax;

    public BreakStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        BreakStatementSyntax = (BreakStatementSyntax)statement.SyntaxNode;
    }
}
