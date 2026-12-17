// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.Builders.Free.Building;

using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Debugging;

internal class DebugBinarySearchTreeBuilder
{
    public static StatementListSyntax GenerateTree(List<Virtual> virtuals)
    {
        var orderedList = virtuals.OrderBy(o => o.Enum).ToList();
        var clauses = orderedList.Select(@virtual => SyntaxFactory.ElseIfClause(SyntaxFactory.ParseExpression($"enum == {@virtual.Enum}"), @virtual.GetVirtual())).ToList();

        var ifClause = clauses.First();
        clauses.RemoveAt(0);

        var tree = SyntaxFactory.IfStatement(ifClause.Condition, ifClause.Body, SyntaxFactory.List(clauses), null);

        return SyntaxFactory.StatementList(tree);
    }
}