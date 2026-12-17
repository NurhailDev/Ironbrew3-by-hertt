// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class LOADK : Virtual
{
    public override Opcode GetOpcode() => Opcode.LOADK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = constants[OP_D]
    ");
}

internal class LOADB : Virtual
{
    public override Opcode GetOpcode() => Opcode.LOADB;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = OP_B == 1
pc = pc + OP_C
    ");
}

internal class LOADB_TRUE : Virtual
{
    public override Opcode GetOpcode() => Opcode.LOADB_TRUE;
    public override StatementListSyntax GetVirtual() => ReadList("\nstack[OP_A] = true\n");
}

internal class LOADB_FALSE : Virtual
{
    public override Opcode GetOpcode() => Opcode.LOADB_FALSE; 
    public override StatementListSyntax GetVirtual() => ReadList("\nstack[OP_A] = false\n");
}


internal class JUMPLOADB : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPLOADB;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = OP_B == 1
pc = pc + 1
    ");
}

internal class JUMPLOADB_TRUE : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPLOADB_TRUE;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = true
pc = pc + 1
    ");
}


internal class JUMPLOADB_FALSE : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPLOADB_FALSE;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = false
pc = pc + 1
    ");
}

internal class LOADN : Virtual
{
    public override Opcode GetOpcode() => Opcode.LOADN;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = OP_D
    ");
}

internal class LOADN_RANGE : Virtual
{
    public override Opcode GetOpcode() => Opcode.LOADN_RANGE;

    public override StatementListSyntax GetVirtual() => ReadList(@"
for i = OP_A, OP_D do
    stack[OP_A] = LOAD_FROM_AUX
end
    ");
}

internal class LOADNIL : Virtual
{
    public override Opcode GetOpcode() => Opcode.LOADNIL;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = nil
    ");
}

internal class LOADNIL_RANGE : Virtual
{
    public override Opcode GetOpcode() => Opcode.LOADNIL_RANGE;

    public override StatementListSyntax GetVirtual() => ReadList(@"
for i = OP_A, OP_B do
    stack[i] = nil
end
    ");
}
