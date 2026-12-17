// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private StatementSyntax BuildWhile(MinAst ins)
    {
        var ws        = (WhileStatementSyntax)ins.SyntaxNode;
        var afterLoop = ComputeAfterConstruct(ws);
        var bodyFirst = FirstBodyPc(ws.Body, fallback: afterLoop);
        return BuildBranch(ws.Condition, bodyFirst, afterLoop);
    }
}