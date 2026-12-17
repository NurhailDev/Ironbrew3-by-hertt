// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private StatementSyntax[] BuildNumericFor(MinAst ins)
    {
        var nfs       = (NumericForStatementSyntax)ins.SyntaxNode;
        var afterLoop = ComputeAfterConstruct(nfs);
        var bodyFirst = FirstBodyPc(nfs.Body, fallback: afterLoop);
        var idx       = ins.Index;

        if (!Options.VaryInstructionFormats)
            return BuildNumericForForm0(nfs, bodyFirst, afterLoop, idx);

        return Roll(4) switch
        {
            0 => BuildNumericForForm0(nfs, bodyFirst, afterLoop, idx),
            1 => BuildNumericForForm1(nfs, bodyFirst, afterLoop, idx),
            2 => BuildNumericForForm2(nfs, bodyFirst, afterLoop, idx),
            _ => BuildNumericForForm3(nfs, bodyFirst, afterLoop, idx),
        };
    }

    private IfStatementSyntax InitOrIncrement_NotFlag(NumericForStatementSyntax nfs, int idx)
    {
        var fvar  = ForVarPrefix      + idx;
        var flim  = ForLimPrefix      + idx;
        var fstp  = ForStpPrefix      + idx;
        var finit = ForInitFlagPrefix + idx;

        var initial = nfs.InitialValue.ToString();
        var final   = nfs.FinalValue.ToString();
        var step    = nfs.StepValue?.ToString() ?? "1";

        return IfStatement(
            ParseExpression($"not {finit}"),
            StatementList(
                ParseStatement($"{fvar} = {initial};"),
                ParseStatement($"{flim} = {final};"),
                ParseStatement($"{fstp} = {step};"),
                ParseStatement($"{finit} = true;")),
            new SyntaxList<ElseIfClauseSyntax>(),
            ElseClause(StatementList(ParseStatement($"{fvar} = {fvar} + {fstp};"))));
    }

    private IfStatementSyntax InitOrIncrement_FlagSet(NumericForStatementSyntax nfs, int idx)
    {
        var fvar  = ForVarPrefix      + idx;
        var flim  = ForLimPrefix      + idx;
        var fstp  = ForStpPrefix      + idx;
        var finit = ForInitFlagPrefix + idx;

        var initial = nfs.InitialValue.ToString();
        var final   = nfs.FinalValue.ToString();
        var step    = nfs.StepValue?.ToString() ?? "1";

        return IfStatement(
            ParseExpression(finit),
            StatementList(ParseStatement($"{fvar} = {fvar} + {fstp};")),
            [],
            ElseClause(StatementList(
                ParseStatement($"{fvar} = {initial};"),
                ParseStatement($"{flim} = {final};"),
                ParseStatement($"{fstp} = {step};"),
                ParseStatement($"{finit} = true;"))));
    }

    private string BoundsCondAsc(string fstp, string fvar, string flim) =>
        $"({fstp} >= 0 and {fvar} <= {flim}) or ({fstp} < 0 and {fvar} >= {flim})";

    private StatementSyntax[] BuildNumericForForm0(NumericForStatementSyntax nfs, int bodyFirst, int afterLoop, int idx)
    {
        var loopVar = nfs.Identifier.ToString();
        var fvar    = ForVarPrefix      + idx;
        var flim    = ForLimPrefix      + idx;
        var fstp    = ForStpPrefix      + idx;
        var finit   = ForInitFlagPrefix + idx;

        var boundsCheck = IfStatement(
            ParseExpression(BoundsCondAsc(fstp, fvar, flim)),
            StatementList(
                ParseStatement($"{loopVar} = {fvar};"),
                BuildPcExit(bodyFirst)),
            new SyntaxList<ElseIfClauseSyntax>(),
            ElseClause(StatementList(
                ParseStatement($"{finit} = nil;"),
                BuildPcExit(afterLoop))));

        return [InitOrIncrement_NotFlag(nfs, idx), boundsCheck];
    }

    private StatementSyntax[] BuildNumericForForm1(NumericForStatementSyntax nfs, int bodyFirst, int afterLoop, int idx)
    {
        var loopVar = nfs.Identifier.ToString();
        var fvar    = ForVarPrefix      + idx;
        var flim    = ForLimPrefix      + idx;
        var fstp    = ForStpPrefix      + idx;
        var finit   = ForInitFlagPrefix + idx;

        var boundsCheck = IfStatement(
            ParseExpression(BoundsCondAsc(fstp, fvar, flim)),
            StatementList(
                ParseStatement($"{loopVar} = {fvar};"),
                BuildPcExit(bodyFirst)),
            new SyntaxList<ElseIfClauseSyntax>(),
            ElseClause(StatementList(
                ParseStatement($"{finit} = nil;"),
                BuildPcExit(afterLoop))));

        return [InitOrIncrement_FlagSet(nfs, idx), boundsCheck];
    }

    private StatementSyntax[] BuildNumericForForm2(NumericForStatementSyntax nfs, int bodyFirst, int afterLoop, int idx)
    {
        var loopVar = nfs.Identifier.ToString();
        var fvar    = ForVarPrefix      + idx;
        var flim    = ForLimPrefix      + idx;
        var fstp    = ForStpPrefix      + idx;
        var finit   = ForInitFlagPrefix + idx;

        var boundsCheck = IfStatement(
            ParseExpression($"not (({fstp} >= 0 and {fvar} <= {flim}) or ({fstp} < 0 and {fvar} >= {flim}))"),
            StatementList(
                ParseStatement($"{finit} = nil;"),
                BuildPcExit(afterLoop)),
            new SyntaxList<ElseIfClauseSyntax>(),
            ElseClause(StatementList(
                ParseStatement($"{loopVar} = {fvar};"),
                BuildPcExit(bodyFirst))));

        return [InitOrIncrement_NotFlag(nfs, idx), boundsCheck];
    }

    private StatementSyntax[] BuildNumericForForm3(NumericForStatementSyntax nfs, int bodyFirst, int afterLoop, int idx)
    {
        var loopVar = nfs.Identifier.ToString();
        var fvar    = ForVarPrefix      + idx;
        var flim    = ForLimPrefix      + idx;
        var fstp    = ForStpPrefix      + idx;
        var finit   = ForInitFlagPrefix + idx;
        var cond    = BoundsCondAsc(fstp, fvar, flim);

        var sideEffects = IfStatement(
            ParseExpression(cond),
            StatementList(ParseStatement($"{loopVar} = {fvar};")),
            [],
            ElseClause(StatementList(ParseStatement($"{finit} = nil;"))));

        StatementSyntax pcUpdate;
        if (Options.EncodePc)
        {
            pcUpdate = ParseStatement(EncodePcTernaryStatement(
                cond,
                trueRealPc:  PcReal(bodyFirst),
                falseRealPc: PcReal(afterLoop)));
        }
        else
        {
            var bodyPcExpr  = bodyFirst  == -1 ? HaltExpr : Pc(bodyFirst).ToString();
            var afterPcExpr = afterLoop == -1 ? HaltExpr : Pc(afterLoop).ToString();
            pcUpdate = ParseStatement(
                $"{PcVar} = ({cond}) and {bodyPcExpr} or {afterPcExpr};");
        }

        return [InitOrIncrement_NotFlag(nfs, idx), sideEffects, pcUpdate];
    }
}