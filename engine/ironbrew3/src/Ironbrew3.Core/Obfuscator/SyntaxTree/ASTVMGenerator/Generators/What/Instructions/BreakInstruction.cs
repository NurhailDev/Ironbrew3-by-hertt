// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private StatementSyntax BuildBreak(MinAst ins)
    {
        var loop = FindEnclosingLoop(ins.SyntaxNode);
        var target = loop != null ? ComputeAfterConstruct(loop) : -1;
        return BuildPcExit(target);
    }
}