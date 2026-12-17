// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private StatementSyntax BuildElseIf(MinAst ins)
    {
        var clause      = (ElseIfClauseSyntax)ins.SyntaxNode;
        var owningIf    = (IfStatementSyntax)clause.Parent!;
        var bodyFirst   = FirstBodyPc(clause.Body, fallback: ComputeAfterConstruct(owningIf));
        var falseTarget = FindFalseTarget(owningIf, clause);
        return BuildBranch(clause.Condition, bodyFirst, falseTarget);
    }
}