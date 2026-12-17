// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private StatementSyntax BuildElse(MinAst ins)
    {
        var clause    = (ElseClauseSyntax)ins.SyntaxNode;
        var owningIf  = (IfStatementSyntax)clause.Parent!;
        var bodyFirst = FirstBodyPc(clause.ElseBody, fallback: ComputeAfterConstruct(owningIf));
        return BuildPcExit(bodyFirst);
    }
}