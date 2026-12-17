// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class ADDK : Virtual
{
    public override Opcode GetOpcode() => Opcode.ADDK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] + constants[OP_C]
    ");
}

internal class SUBK : Virtual
{
    public override Opcode GetOpcode() => Opcode.SUBK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] - constants[OP_C]
    ");
}

internal class SUBRK : Virtual
{
    public override Opcode GetOpcode() => Opcode.SUBRK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = constants[OP_B] - stack[OP_C]
    ");
}
internal class MULK : Virtual
{
    public override Opcode GetOpcode() => Opcode.MULK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] * constants[OP_C]
    ");
}

internal class DIVK : Virtual
{
    public override Opcode GetOpcode() => Opcode.DIVK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] / constants[OP_C]
    ");
}

internal class DIVRK : Virtual
{
    public override Opcode GetOpcode() => Opcode.DIVRK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = constants[OP_B] / stack[OP_C]
    ");
}

internal class POWK : Virtual
{
    public override Opcode GetOpcode() => Opcode.POWK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] ^ constants[OP_C]
    ");
}

internal class MODK : Virtual
{
    public override Opcode GetOpcode() => Opcode.MODK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] % constants[OP_C]
    ");
}