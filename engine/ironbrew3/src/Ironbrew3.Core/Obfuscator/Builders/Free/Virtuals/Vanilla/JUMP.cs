// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class JUMP : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMP;

    public override StatementListSyntax GetVirtual() => ReadList(@"
pc = OP_D
    ");
}

internal class JUMPIF : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPIF;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if stack[OP_A] then
	pc = OP_D
end
    ");
}

internal class JUMPIFNOT : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPIFNOT;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if not stack[OP_A] then
	pc = OP_D
end
    ");
}

internal class JUMPIFEQ : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPIFEQ;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if stack[OP_A] == stack[auxValues[1]] then
	pc = OP_D
end
    ");
}

internal class JUMPIFLE : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPIFLE;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if stack[OP_A] <= stack[auxValues[1]] then
	pc = OP_D
end
    ");
}

internal class JUMPIFLT : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPIFLT;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if stack[OP_A] < stack[auxValues[1]] then
	pc = OP_D
end
    ");
}

internal class JUMPIFNOTEQ : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPIFNOTEQ;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if stack[OP_A] == stack[auxValues[1]] then
else
	pc = OP_D
end
    ");
}

internal class JUMPIFNOTLE : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPIFNOTLE;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if stack[OP_A] <= stack[auxValues[1]] then
else
	pc = OP_D
end
    ");
}

internal class JUMPIFNOTLT : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPIFNOTLT;

    public override StatementListSyntax GetVirtual() => ReadList(@"
if stack[OP_A] < stack[auxValues[1]] then
else
	pc = OP_D
end
    ");
}