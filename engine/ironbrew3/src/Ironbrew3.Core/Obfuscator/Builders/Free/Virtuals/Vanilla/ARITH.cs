// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes;

internal class ADD : Virtual
{
    public override Opcode GetOpcode() => Opcode.ADD;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] + stack[OP_C]
    ");
}

internal class SUB : Virtual
{
    public override Opcode GetOpcode() => Opcode.SUB;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] - stack[OP_C]
    ");
}

internal class MUL : Virtual
{
    public override Opcode GetOpcode() => Opcode.MUL;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] * stack[OP_C]
    ");
}

internal class DIV : Virtual
{
    public override Opcode GetOpcode() => Opcode.DIV;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] / stack[OP_C]
    ");
}

internal class POW : Virtual
{
    public override Opcode GetOpcode() => Opcode.POW;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] ^ stack[OP_C]
    ");
}

internal class MOD : Virtual
{
    public override Opcode GetOpcode() => Opcode.MOD;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] % stack[OP_C]
    ");
}