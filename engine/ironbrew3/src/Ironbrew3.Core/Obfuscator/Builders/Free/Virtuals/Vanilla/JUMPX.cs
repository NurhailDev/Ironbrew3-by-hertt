// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

// These a little bad atm go fix @myself (herrtt) : TODO
internal class JUMPXEQKNIL_0 : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPXEQKNIL_0;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if stack[OP_A] then
else
    pc = OP_D;
end;
    ");
}

internal class JUMPXEQKNIL_1 : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPXEQKNIL_1;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if stack[OP_A] then
	pc = OP_D;
end;
    ");
}

internal class JUMPXEQKB_0_0 : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPXEQKB_0_0;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if ((stack[OP_A] and 0 or 1) == 0) == false then
	pc = OP_D;
end;
    ");
}

internal class JUMPXEQKB_0_1 : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPXEQKB_0_1;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if ((stack[OP_A] and 0 or 1) == 0) == true then
	pc = OP_D;
end;
    ");
}

internal class JUMPXEQKB_1_0 : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPXEQKB_1_0;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if ((stack[OP_A] and 0 or 1) == 1) == false then
	pc = OP_D;
end;
    ");
}

internal class JUMPXEQKB_1_1 : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPXEQKB_1_1;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if ((stack[OP_A] and 0 or 1) == 1) == true then
	pc = OP_D;
end;
    ");
}

internal class JUMPXEQKN_0 : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPXEQKN_0;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if constants[auxValues[1]] == stack[OP_A] then 
    pc = OP_D
end
    ");
}

internal class JUMPXEQKN_1 : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPXEQKN_1;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if constants[auxValues[1]] ~= stack[OP_A] then 
    pc = OP_D
end
    ");
}

internal class JUMPXEQKS_0 : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPXEQKS_0;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if constants[auxValues[1]] == stack[OP_A] then
else
    pc = OP_D 
end;
    ");
}

internal class JUMPXEQKS_1 : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPXEQKS_1;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if constants[auxValues[1]] == stack[OP_A] then
	pc = OP_D 
end;
    ");
}