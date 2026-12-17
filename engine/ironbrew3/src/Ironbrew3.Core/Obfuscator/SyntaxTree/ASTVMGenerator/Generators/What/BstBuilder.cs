// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private List<StatementSyntax> BuildDispatchBody(List<DispatchEntry> entries)
    {
        var hot = SelectHotBlocks(entries);
        var cold = entries.Where(e => !hot.Contains(e))
                          .OrderBy(e => e.PcValue)
                          .ToList();

        var stmts = new List<StatementSyntax>();

        if (hot.Count == 0)
        {
            var bst = BuildBst(cold, 0, cold.Count - 1);
            stmts.AddRange(bst.Statements);
            return stmts;
        }

        var elseIfs = new List<ElseIfClauseSyntax>();
        for (int i = 1; i < hot.Count; i++)
        {
            elseIfs.Add(ElseIfClause(
                ParseExpression($"{PcVar} == {hot[i].PcValue}"),
                StatementList(hot[i].Body)));
        }

        var coldBst = BuildBst(cold, 0, cold.Count - 1);

        stmts.Add(IfStatement(
            ParseExpression($"{PcVar} == {hot[0].PcValue}"),
            StatementList(hot[0].Body),
            new SyntaxList<ElseIfClauseSyntax>(elseIfs),
            ElseClause(coldBst)));

        return stmts;
    }

    private List<DispatchEntry> SelectHotBlocks(List<DispatchEntry> entries)
    {
        var k = Options.HotBlockFastLaneCount;
        if (k <= 0) return [];

        return entries
            .Where(e => !e.IsFake && e.Hotness > 0)
            .OrderByDescending(e => e.Hotness)
            .ThenBy(e => e.PcValue)
            .Take(k)
            .ToList();
    }

    private int LoopNestingDepth(MinAst ins)
    {
        var depth = 0;
        for (var cur = ins.SyntaxNode.Parent; cur != null; cur = cur.Parent)
        {
            if (cur is WhileStatementSyntax or RepeatUntilStatementSyntax or NumericForStatementSyntax or GenericForStatementSyntax)
                depth++;
        }
        return depth;
    }


    private StatementListSyntax BuildBst(List<DispatchEntry> entries, int low, int high)
    {
        if (low > high)  return StatementList();
        if (low == high) return WrapMaybeOpaque(StatementList(entries[low].Body));

        if (Options.LinearScanThreshold > 0
            && (high - low + 1) <= Options.LinearScanThreshold)
        {
            return WrapMaybeOpaque(BuildLinearScan(entries, low, high));
        }

        var mid = (low + high + 1) / 2;
        var pivot = PolyPivot(entries, mid - 1, mid);

        var leftBst  = BuildBst(entries, low, mid - 1);
        var rightBst = BuildBst(entries, mid, high);

        var node = IfStatement(
            ParseExpression($"{PcVar} < {pivot}"),
            leftBst,
            [],
            ElseClause(rightBst));

        return WrapMaybeOpaque(StatementList(node));
    }

    private StatementListSyntax BuildLinearScan(List<DispatchEntry> entries, int low, int high)
    {
        var head = entries[low];
        var elseIfs = new List<ElseIfClauseSyntax>();
        for (var i = low + 1; i < high; i++)
        {
            elseIfs.Add(ElseIfClause(
                ParseExpression($"{PcVar} == {entries[i].PcValue}"),
                StatementList(entries[i].Body)));
        }

        return StatementList(IfStatement(
            ParseExpression($"{PcVar} == {head.PcValue}"),
            StatementList(head.Body),
            new SyntaxList<ElseIfClauseSyntax>(elseIfs),
            ElseClause(StatementList(entries[high].Body))));
    }

    private long PolyPivot(List<DispatchEntry> entries, int leftHigh, int rightLow)
    {
        long defaultPivot = entries[rightLow].PcValue;
        if (!Options.GappedPivots) return defaultPivot;

        long lo = entries[leftHigh].PcValue + 1;
        var hi = entries[rightLow].PcValue;
        if (hi <= lo) return defaultPivot;

        var range = hi - lo + 1;
        if (range > int.MaxValue) return defaultPivot;

        return lo + Roll((int)range);
    }

    private StatementListSyntax WrapMaybeOpaque(StatementListSyntax body)
    {
        if (!Options.EmitOpaquePredicates) return body;
        if (_rollingKeyNames.Count == 0) return body;
        if (!ChanceHits(Options.OpaquePredicateChancePct)) return body;

        var predicate = OpaqueTrueExpr();
        var wrapped = IfStatement(
            ParseExpression(predicate),
            body,
            [],
            null);
        return StatementList(wrapped);
    }
    
    private string OpaqueTrueExpr()
    {
        var key = _rollingKeyNames[Roll(_rollingKeyNames.Count)];
        var n = Roll(99) + 1;

        return Roll(3) switch
        {
            0 => $"({key} + {n} - {key}) == {n}",
            1 => $"({key} - {key} + {n}) == {n}",
            _ => $"({key} * 0 + {n}) == {n}",
        };
    }
}