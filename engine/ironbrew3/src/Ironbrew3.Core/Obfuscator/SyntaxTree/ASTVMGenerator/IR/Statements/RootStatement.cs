// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class RootStatement : MinAst
{
    public RootStatement(AstBlock root, StatementSyntax seperatedAst, bool incementIndex = true) : base(root, seperatedAst, incementIndex)
    {
    }

    public RootStatement(AstBlock root, LuaSyntaxNode seperatedAst, bool incementIndex = true) : base(root, seperatedAst, incementIndex)
    {
    }
}