// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    public int ComputeNextPc(MinAst ins)
    {
        var stmt = ins.SyntaxNode;
        var parent = stmt.Parent;
        if (parent is not StatementListSyntax sl)
            return -1;

        var idx = sl.Statements.IndexOf((StatementSyntax)stmt);
        if (idx >= 0 && idx + 1 < sl.Statements.Count)
            return FindIndexFor(sl.Statements[idx + 1]);

        return AfterBlockOwner(sl.Parent);
    }

    public int ComputeAfterConstruct(SyntaxNode construct)
    {
        while (true)
        {
            var parent = construct.Parent;
            switch (parent)
            {
                case StatementListSyntax sl when construct is StatementSyntax stmt:
                {
                    var idx = sl.Statements.IndexOf(stmt);
                    if (idx >= 0 && idx + 1 < sl.Statements.Count)
                        return FindIndexFor(sl.Statements[idx + 1]);

                    return AfterBlockOwner(sl.Parent);
                }
                case null:
                    return -1;
                
                default:
                    construct = parent;
                    continue;
            }
        }
    }

    private int AfterBlockOwner(SyntaxNode? owner)
    {
        switch (owner)
        {
            case WhileStatementSyntax ws:        return FindIndexFor(ws);
            case RepeatUntilStatementSyntax rs:  return FindIndexFor(rs);
            case NumericForStatementSyntax nfs:  return FindIndexFor(nfs);
            case GenericForStatementSyntax gfs:  return FindIndexFor(gfs);

            case IfStatementSyntax ifs:          return ComputeAfterConstruct(ifs);
            case ElseIfClauseSyntax eifc:        return ComputeAfterConstruct(eifc.Parent!);
            case ElseClauseSyntax elc:           return ComputeAfterConstruct(elc.Parent!);

            case CompilationUnitSyntax:          return -1;
            case null:                           return -1;

            default:                             return ComputeAfterConstruct(owner);
        }
    }

    public int FirstBodyPc(StatementListSyntax? body, int fallback)
    {
        if (body == null || body.Statements.Count == 0) return fallback;
        return FindIndexFor(body.Statements[0]);
    }

    private static SyntaxNode? FindEnclosingLoop(SyntaxNode? node)
    {
        for (var cur = node?.Parent; cur != null; cur = cur.Parent)
        {
            if (cur is WhileStatementSyntax or RepeatUntilStatementSyntax or NumericForStatementSyntax or GenericForStatementSyntax)
                return cur;
        }
        return null;
    }

    public int FindIndexFor(SyntaxNode node)
    {
        foreach (var m in AstBlock.IRFormat.Where(m => ReferenceEquals(m.SyntaxNode, node)))
            return m.Index;
        return -1;
    }
}