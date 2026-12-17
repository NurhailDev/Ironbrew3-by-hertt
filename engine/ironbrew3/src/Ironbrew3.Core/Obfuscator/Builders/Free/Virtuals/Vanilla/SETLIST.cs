// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class SETLIST : Virtual
{
    public override Opcode GetOpcode() => Opcode.SETLIST;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local c = OP_C - 1
if c == -1 then
	c = top - OP_B + 1
end

table_move(stack, OP_B, OP_B + c - 1, auxValues[1], stack[OP_A])
    ");
}

internal class SETLIST_MULTRET : Virtual
{
    public override Opcode GetOpcode() => Opcode.SETLIST_MULTRET;

    public override StatementListSyntax GetVirtual() => ReadList(@"
table_move(stack, OP_B, OP_B + (top - OP_B), auxValues[1], stack[OP_A])
    ");
}