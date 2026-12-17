// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private IfStatementSyntax BuildRepeat(MinAst ins)
    {
        var rs        = (RepeatUntilStatementSyntax)ins.SyntaxNode;
        var afterLoop = ComputeAfterConstruct(rs);
        var bodyFirst = FirstBodyPc(rs.Body, fallback: afterLoop);

        if (!Options.VaryInstructionFormats)
            return BuildRepeatForm0(rs, bodyFirst, afterLoop, ins.Index);

        return Roll(3) switch
        {
            0 => BuildRepeatForm0(rs, bodyFirst, afterLoop, ins.Index),
            1 => BuildRepeatForm1(rs, bodyFirst, afterLoop, ins.Index),
            _ => BuildRepeatForm2(rs, bodyFirst, afterLoop, ins.Index),
        };
    }

    private IfStatementSyntax BuildRepeatForm0(RepeatUntilStatementSyntax rs, int bodyFirst, int afterLoop, int idx)
    {
        var flag = RepeatFlagPrefix + idx;

        var firstEntryThen = StatementList(
            ParseStatement($"{flag} = true;"),
            BuildPcExit(bodyFirst));

        var untilTest = IfStatement(
            rs.Condition,
            StatementList(
                ParseStatement($"{flag} = nil;"),
                BuildPcExit(afterLoop)),
            [],
            ElseClause(StatementList(BuildPcExit(bodyFirst))));

        return IfStatement(
            ParseExpression($"not {flag}"),
            firstEntryThen,
            [],
            ElseClause(StatementList(untilTest)));
    }

    private IfStatementSyntax BuildRepeatForm1(RepeatUntilStatementSyntax rs, int bodyFirst, int afterLoop, int idx)
    {
        var flag = RepeatFlagPrefix + idx;

        var untilTest = IfStatement(
            rs.Condition,
            StatementList(
                ParseStatement($"{flag} = nil;"),
                BuildPcExit(afterLoop)),
            new SyntaxList<ElseIfClauseSyntax>(),
            ElseClause(StatementList(BuildPcExit(bodyFirst))));

        var firstEntry = StatementList(
            ParseStatement($"{flag} = true;"),
            BuildPcExit(bodyFirst));

        return IfStatement(
            ParseExpression(flag),
            StatementList(untilTest),
            new SyntaxList<ElseIfClauseSyntax>(),
            ElseClause(firstEntry));
    }

    private IfStatementSyntax BuildRepeatForm2(RepeatUntilStatementSyntax rs, int bodyFirst, int afterLoop, int idx)
    {
        var flag = RepeatFlagPrefix + idx;

        var firstEntryThen = StatementList(
            ParseStatement($"{flag} = true;"),
            BuildPcExit(bodyFirst));

        var untilTest = IfStatement(
            ParseExpression($"not ({rs.Condition})"),
            StatementList(BuildPcExit(bodyFirst)),
            [],
            ElseClause(StatementList(
                ParseStatement($"{flag} = nil;"),
                BuildPcExit(afterLoop))));

        return IfStatement(
            ParseExpression($"not {flag}"),
            firstEntryThen,
            [],
            ElseClause(StatementList(untilTest)));
    }
}