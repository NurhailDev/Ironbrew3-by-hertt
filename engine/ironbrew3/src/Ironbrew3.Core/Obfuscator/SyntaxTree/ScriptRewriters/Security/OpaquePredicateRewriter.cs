// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.ScriptRewriters.Security;

public class OpaquePredicateRewriter : LuaSyntaxRewriter
{
    
    public override SyntaxNode? VisitLocalFunctionDeclarationStatement(LocalFunctionDeclarationStatementSyntax node)
    {
        // Prevent the generalised iterators and interpreter loops from being flattened
        if (node.Name.Name is "iterator" or "dispatch" || node.Name.Name.Contains("read"))
            return node; 
        
        return base.VisitLocalFunctionDeclarationStatement(node);
    }

    
    public override SyntaxNode? VisitReturnStatement(ReturnStatementSyntax node)
    {
        // Don't rewrite the arguments, only the Body
        // return (function(...) BODY end)(ARGUMENTS)
        
        // Also mby add so we dont go crazy on the dispatch func? Speed?
        if (node.Parent?.Parent is not CompilationUnitSyntax 
            && node.Parent?.Parent?.Parent is not CompilationUnitSyntax) return base.VisitReturnStatement(node);
        if (node.Expressions[0] is not FunctionCallExpressionSyntax) return base.VisitReturnStatement(node);
        
        var a = (FunctionCallExpressionSyntax)node.Expressions[0];
        return SyntaxFactory.ReturnStatement(SyntaxFactory.SingletonSeparatedList<ExpressionSyntax>(
                SyntaxFactory.FunctionCallExpression(
                        (PrefixExpressionSyntax)Visit(a.Expression),
                        a.Argument
                )));
    }
    
    public override SyntaxNode? VisitLiteralExpression(LiteralExpressionSyntax node)
    {
        if (!node.IsKind(SyntaxKind.NumericalLiteralExpression))
            return base.VisitLiteralExpression(node);
        
        // check if the number is an integer
        // WTF??
        // dummy push
        var valueObj = node.Token.Value;

        return valueObj switch
        {
            double d when d != 0 =>
                ParseExpression(
                    OpaquePredicateGenerator.GenerateOpaquePredicate(d, maxRandom: 15)
                ).NormalizeWhitespace(),

            long l when l != 0 =>
                ParseExpression(
                    OpaquePredicateGenerator.GenerateOpaquePredicate(l, maxRandom: 10)
                ).NormalizeWhitespace(),

            _ => base.VisitLiteralExpression(node)
        };

        
    }
}