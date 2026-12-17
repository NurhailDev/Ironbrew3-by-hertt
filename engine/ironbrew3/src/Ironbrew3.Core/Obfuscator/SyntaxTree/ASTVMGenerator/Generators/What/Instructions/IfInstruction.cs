// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private StatementSyntax BuildIf(MinAst ins)
    {
        var ifs        = (IfStatementSyntax)ins.SyntaxNode;
        var bodyFirst  = FirstBodyPc(ifs.Body, fallback: ComputeAfterConstruct(ifs));
        var elseTarget = FindFalseTarget(ifs, null);
        return BuildBranch(ifs.Condition, bodyFirst, elseTarget);
    }

    public int FindFalseTarget(IfStatementSyntax ifs, ElseIfClauseSyntax? currentClause)
    {
        var startIdx = 0;
        if (currentClause != null)
            startIdx = ifs.ElseIfClauses.IndexOf(currentClause) + 1;

        if (startIdx < ifs.ElseIfClauses.Count)
            return FindIndexFor(ifs.ElseIfClauses[startIdx]);

        if (ifs.ElseClause != null)
            return FindIndexFor(ifs.ElseClause);

        return ComputeAfterConstruct(ifs);
    }
}