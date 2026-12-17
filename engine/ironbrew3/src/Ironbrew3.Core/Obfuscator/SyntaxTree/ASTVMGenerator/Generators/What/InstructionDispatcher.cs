// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    public IEnumerable<StatementSyntax> BuildInstructionBody(MinAst ins)
    {
        switch (ins.StatementOpcode)
        {
            case StatementOpcode.LocalVariableDeclaration:
                return BuildLocalVariable(ins);

            case StatementOpcode.LocalFunctionDeclaration:
                return BuildLocalFunction(ins);

            case StatementOpcode.AssignmentStatement:
                return BuildAssignment(ins);

            case StatementOpcode.ExpressionStatement:
                return BuildExpressionStatement(ins);

            case StatementOpcode.FunctionDeclaration:
                return BuildFunctionDeclaration(ins);

            case StatementOpcode.ReturnStatement:
                return BuildReturn(ins);

            case StatementOpcode.BreakStatement:
                return new[] { BuildBreak(ins) };

            case StatementOpcode.IfStatement:
                return new[] { BuildIf(ins) };

            case StatementOpcode.ElseIfStatement:
                return new[] { BuildElseIf(ins) };

            case StatementOpcode.ElseStatement:
                return new[] { BuildElse(ins) };

            case StatementOpcode.WhileStatement:
                return new[] { BuildWhile(ins) };

            case StatementOpcode.RepeatStatement:
                return new[] { BuildRepeat(ins) };

            case StatementOpcode.NumericalForStatement:
                return BuildNumericFor(ins);

            case StatementOpcode.GenericForStatement:
                return BuildGenericFor(ins);

            case StatementOpcode.JumpStatement:
                return BuildJump(ins);

            default:
                return new[] { BuildAdvance(ins) };
        }
    }

    public StatementSyntax BuildAdvance(MinAst ins)
    {
        var next = ComputeNextPc(ins);
        return BuildPcExit(next);
    }
}