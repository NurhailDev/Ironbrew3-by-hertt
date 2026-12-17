// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private string PcExpr(int originalPc)
    {
        if (originalPc == -1) return HaltExpr;
        return Pc(originalPc).ToString();
    }

    public StatementSyntax BuildPcExit(int originalPc)
    {
        if (!Options.EncodePc)
        {
            var v = PcExpr(originalPc);

            if (!Options.VaryInstructionFormats)
                return ParseStatement($"{PcVar} = {v};");

            if (Options.OptimizeForSpeed)
                return ParseStatement($"{PcVar} = {v};");

            return Roll(3) switch
            {
                0 => ParseStatement($"{PcVar} = {v};"),
                1 => ParseStatement($"do {PcVar} = {v}; end"),
                _ => ParseStatement($"{PcVar} = ({v});"),
            };
        }

        var (lhs, rhs) = EncodePcAssignParts(PcReal(originalPc));
        var core = $"{lhs} = {rhs};";

        if (!Options.VaryInstructionFormats || Options.OptimizeForSpeed)
            return ParseStatement(core);

        return Roll(3) switch
        {
            0 => ParseStatement(core),
            1 => ParseStatement($"do {core} end"),
            _ => ParseStatement(core),
        };
    }

    public StatementSyntax BuildBranch(ExpressionSyntax cond, int truePc, int falsePc)
    {
        if (!Options.VaryInstructionFormats)
            return BaselineIfBranch(cond, truePc, falsePc);

        switch (Roll(5))
        {
            case 0:
                return BaselineIfBranch(cond, truePc, falsePc);

            case 1:
                return IfStatement(
                    ParseExpression($"not ({cond})"),
                    StatementList(BuildPcExit(falsePc)),
                    [],
                    ElseClause(StatementList(BuildPcExit(truePc))));

            case 2:
                if (Options.EncodePc)
                {
                    return ParseStatement(
                        EncodePcTernaryStatement(cond.ToString(),
                            PcReal(truePc), PcReal(falsePc)));
                }
                else
                {
                    var t = PcExpr(truePc);
                    var f = PcExpr(falsePc);
                    return ParseStatement($"{PcVar} = ({cond}) and {t} or {f};");
                }

            case 3:
                return DoStatement(StatementList(BaselineIfBranch(cond, truePc, falsePc)));

            case 4:
                return IfStatement(
                    cond,
                    StatementList(BuildPcExit(truePc)),
                    new SyntaxList<ElseIfClauseSyntax>(new[]
                    {
                        ElseIfClause(
                            ParseExpression("true"),
                            StatementList(BuildPcExit(falsePc))),
                    }),
                    null);

            default:
                return SplitBranch(cond, truePc, falsePc);
        }
    }

    private IfStatementSyntax BaselineIfBranch(ExpressionSyntax cond, int truePc, int falsePc)
    {
        return IfStatement(
            cond,
            StatementList(BuildPcExit(truePc)),
            [],
            ElseClause(StatementList(BuildPcExit(falsePc))));
    }

    private DoStatementSyntax SplitBranch(ExpressionSyntax cond, int truePc, int falsePc)
    {
        var inner = StatementList(
            BuildPcExit(falsePc),
            IfStatement(
                cond,
                StatementList(BuildPcExit(truePc)),
                [],
                null));

        return DoStatement(inner);
    }
}