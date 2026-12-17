// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Compilation.ValueTracking;

internal class FunctionWalker : LuaSyntaxWalker
{
    public readonly List<SyntaxNode> Functions = new();

    private void Assign(ExpressionSyntax var)
    {
        // Todo
    }
    
    public override void VisitLocalFunctionDeclarationStatement(LocalFunctionDeclarationStatementSyntax node)
    {
        Functions.Add(node);
        base.VisitLocalFunctionDeclarationStatement(node);
    }

    public override void VisitFunctionDeclarationStatement(FunctionDeclarationStatementSyntax node)
    {
        Functions.Add(node);
        base.VisitFunctionDeclarationStatement(node);
    }

    public override void VisitAnonymousFunctionExpression(AnonymousFunctionExpressionSyntax node)
    {
        Functions.Add(node);
        base.VisitAnonymousFunctionExpression(node);
    }
}