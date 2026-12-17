// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private StatementSyntax[] BuildGenericFor(MinAst ins)
    {
        var gfs       = (GenericForStatementSyntax)ins.SyntaxNode;
        var afterLoop = ComputeAfterConstruct(gfs);
        var bodyFirst = FirstBodyPc(gfs.Body, fallback: afterLoop);
        var idx       = ins.Index;

        if (!Options.VaryInstructionFormats)
            return BuildGenericForForm0(gfs, bodyFirst, afterLoop, idx);

        return Roll(3) switch
        {
            0 => BuildGenericForForm0(gfs, bodyFirst, afterLoop, idx),
            1 => BuildGenericForForm1(gfs, bodyFirst, afterLoop, idx),
            _ => BuildGenericForForm2(gfs, bodyFirst, afterLoop, idx),
        };
    }

    private IfStatementSyntax GenericForInit(GenericForStatementSyntax gfs, int idx)
    {
        var gf      = GenericForFnPrefix    + idx;
        var gs      = GenericForStatePrefix + idx;
        var gvar    = GenericForVarPrefix   + idx;
        var gfinit  = GenericForFlagPrefix  + idx;

        var initExpr = string.Join(", ", gfs.Expressions.Select(e => e.ToString()));

        return IfStatement(
            ParseExpression($"not {gfinit}"),
            StatementList(
                ParseStatement($"{gf}, {gs}, {gvar} = {initExpr};"),
                ParseStatement($"{gfinit} = true;")),
            [],
            null);
    }

    private StatementSyntax[] BuildGenericForForm0(GenericForStatementSyntax gfs, int bodyFirst, int afterLoop, int idx)
    {
        var gf      = GenericForFnPrefix    + idx;
        var gs      = GenericForStatePrefix + idx;
        var gvar    = GenericForVarPrefix   + idx;
        var gfinit  = GenericForFlagPrefix  + idx;
        var loopVars = string.Join(", ", gfs.Identifiers.Select(id => id.ToString()));
        var firstLoopVar = gfs.Identifiers.First().ToString();

        var pump = ParseStatement($"{loopVars} = {gf}({gs}, {gvar});");

        var test = IfStatement(
            ParseExpression($"{firstLoopVar} == nil"),
            StatementList(
                ParseStatement($"{gfinit} = nil;"),
                BuildPcExit(afterLoop)),
            [],
            ElseClause(StatementList(
                ParseStatement($"{gvar} = {firstLoopVar};"),
                BuildPcExit(bodyFirst))));

        return [GenericForInit(gfs, idx), pump, test];
    }

    private StatementSyntax[] BuildGenericForForm1(GenericForStatementSyntax gfs, int bodyFirst, int afterLoop, int idx)
    {
        var gf      = GenericForFnPrefix    + idx;
        var gs      = GenericForStatePrefix + idx;
        var gvar    = GenericForVarPrefix   + idx;
        var gfinit  = GenericForFlagPrefix  + idx;
        var loopVars = string.Join(", ", gfs.Identifiers.Select(id => id.ToString()));
        var firstLoopVar = gfs.Identifiers.First().ToString();

        var pump = ParseStatement($"{loopVars} = {gf}({gs}, {gvar});");

        var test = IfStatement(
            ParseExpression($"{firstLoopVar} ~= nil"),
            StatementList(
                ParseStatement($"{gvar} = {firstLoopVar};"),
                BuildPcExit(bodyFirst)),
            [],
            ElseClause(StatementList(
                ParseStatement($"{gfinit} = nil;"),
                BuildPcExit(afterLoop))));

        return [GenericForInit(gfs, idx), pump, test];
    }

    private StatementSyntax[] BuildGenericForForm2(GenericForStatementSyntax gfs, int bodyFirst, int afterLoop, int idx)
    {
        var gf      = GenericForFnPrefix    + idx;
        var gs      = GenericForStatePrefix + idx;
        var gvar    = GenericForVarPrefix   + idx;
        var gfinit  = GenericForFlagPrefix  + idx;
        var loopVars = string.Join(", ", gfs.Identifiers.Select(id => id.ToString()));
        var firstLoopVar = gfs.Identifiers.First().ToString();

        var pump = ParseStatement($"{loopVars} = {gf}({gs}, {gvar});");

        var sideEffects = IfStatement(
            ParseExpression($"{firstLoopVar} == nil"),
            StatementList(ParseStatement($"{gfinit} = nil;")),
            [],
            ElseClause(StatementList(ParseStatement($"{gvar} = {firstLoopVar};"))));

        StatementSyntax pcUpdate;
        if (Options.EncodePc)
        {
            pcUpdate = ParseStatement(EncodePcTernaryStatement(
                $"{firstLoopVar} == nil",
                trueRealPc:  PcReal(afterLoop),
                falseRealPc: PcReal(bodyFirst)));
        }
        else
        {
            var bodyPcExpr  = bodyFirst  == -1 ? HaltExpr : Pc(bodyFirst).ToString();
            var afterPcExpr = afterLoop == -1 ? HaltExpr : Pc(afterLoop).ToString();
            pcUpdate = ParseStatement(
                $"{PcVar} = ({firstLoopVar} == nil) and {afterPcExpr} or {bodyPcExpr};");
        }

        return [GenericForInit(gfs, idx), pump, sideEffects, pcUpdate];
    }
}