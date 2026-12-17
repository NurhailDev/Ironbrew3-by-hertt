// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private static bool IsLinearOpcode(StatementOpcode op) => op switch
    {
        StatementOpcode.LocalVariableDeclaration => true,
        StatementOpcode.LocalFunctionDeclaration => true,
        StatementOpcode.AssignmentStatement      => true,
        StatementOpcode.ExpressionStatement      => true,
        StatementOpcode.FunctionDeclaration      => true,
        _                                        => false,
    };

    private HashSet<int> ComputeLeaders(List<MinAst> instructions)
    {
        var leaders = new HashSet<int> { instructions[0].Index };

        foreach (var ins in instructions)
        {
            switch (ins.StatementOpcode)
            {
                case StatementOpcode.IfStatement:
                {
                    var ifs = (IfStatementSyntax)ins.SyntaxNode;
                    var afterIf = ComputeAfterConstruct(ifs);
                    leaders.Add(afterIf);
                    leaders.Add(FirstBodyPc(ifs.Body, afterIf));
                    leaders.Add(FindFalseTarget(ifs, null));
                    break;
                }
                case StatementOpcode.ElseIfStatement:
                {
                    var clause = (ElseIfClauseSyntax)ins.SyntaxNode;
                    var owningIf = (IfStatementSyntax)clause.Parent!;
                    var afterIf = ComputeAfterConstruct(owningIf);
                    leaders.Add(afterIf);
                    leaders.Add(FirstBodyPc(clause.Body, afterIf));
                    leaders.Add(FindFalseTarget(owningIf, clause));
                    break;
                }
                case StatementOpcode.ElseStatement:
                {
                    var clause = (ElseClauseSyntax)ins.SyntaxNode;
                    var owningIf = (IfStatementSyntax)clause.Parent!;
                    var afterIf = ComputeAfterConstruct(owningIf);
                    leaders.Add(afterIf);
                    leaders.Add(FirstBodyPc(clause.ElseBody, afterIf));
                    break;
                }
                case StatementOpcode.WhileStatement:
                {
                    var ws = (WhileStatementSyntax)ins.SyntaxNode;
                    var afterLoop = ComputeAfterConstruct(ws);
                    leaders.Add(FirstBodyPc(ws.Body, afterLoop));
                    leaders.Add(afterLoop);
                    leaders.Add(ins.Index);
                    break;
                }
                case StatementOpcode.RepeatStatement:
                {
                    var rs = (RepeatUntilStatementSyntax)ins.SyntaxNode;
                    var afterLoop = ComputeAfterConstruct(rs);
                    leaders.Add(FirstBodyPc(rs.Body, afterLoop));
                    leaders.Add(afterLoop);
                    leaders.Add(ins.Index);
                    break;
                }
                case StatementOpcode.NumericalForStatement:
                {
                    var nfs = (NumericForStatementSyntax)ins.SyntaxNode;
                    var afterLoop = ComputeAfterConstruct(nfs);
                    leaders.Add(FirstBodyPc(nfs.Body, afterLoop));
                    leaders.Add(afterLoop);
                    leaders.Add(ins.Index);
                    break;
                }
                case StatementOpcode.GenericForStatement:
                {
                    var gfs = (GenericForStatementSyntax)ins.SyntaxNode;
                    var afterLoop = ComputeAfterConstruct(gfs);
                    leaders.Add(FirstBodyPc(gfs.Body, afterLoop));
                    leaders.Add(afterLoop);
                    leaders.Add(ins.Index);
                    break;
                }
                case StatementOpcode.BreakStatement:
                {
                    var loop = FindEnclosingLoop(ins.SyntaxNode);
                    if (loop != null)
                        leaders.Add(ComputeAfterConstruct(loop));
                    break;
                }
                case StatementOpcode.JumpStatement:
                {
                    var t = ins.StatementIR.JumpReferenceStatement?.Index ?? -1;
                    if (t >= 0) leaders.Add(t);
                    break;
                }
            }
        }

        leaders.Remove(-1);
        return leaders;
    }

    private List<List<MinAst>> GroupIntoBlocks(List<MinAst> instructions, HashSet<int> leaders)
    {
        var blocks  = new List<List<MinAst>>();
        var current = new List<MinAst>();

        foreach (var ins in instructions)
        {
            if (current.Count == 0) { current.Add(ins); continue; }
            if ( Options.OptimizeForSpeed && current.Count == Options.SuperOpcodeStatementThreshold) { blocks.Add(current); current = [ins]; continue; }
            if ( !Options.OptimizeForSpeed && current.Count == 1) { blocks.Add(current); current = [ins]; continue; }
            
            var prev = current[^1];

            var canExtend = IsLinearOpcode(prev.StatementOpcode)
                         && IsLinearOpcode(ins.StatementOpcode)
                         && ComputeNextPc(prev) == ins.Index
                         && !leaders.Contains(ins.Index);

            if (canExtend)
                current.Add(ins);
            else
            {
                blocks.Add(current);
                current = [ins];
            }
        }

        if (current.Count > 0) blocks.Add(current);
        return blocks;
    }
}