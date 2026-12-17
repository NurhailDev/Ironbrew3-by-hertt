// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class CALL_MULTPARAMS : Virtual
{
    public override Opcode GetOpcode() => Opcode.CALL_MULTPARAMS;

    public override StatementListSyntax GetVirtual() => ReadList(@"
-- B = 0
local ret_list = table_pack(
	stack[OP_A](table_unpack(stack, OP_A + 1, top))
)

local ret_num = ret_list.n
if OP_B == 0 then
	top = OP_A + ret_num - 1
else
	ret_num = OP_B
end

table_move(ret_list, 1, ret_num, OP_A, stack) 
    ");
}

internal class CALL_MULTRETURN : Virtual
{
	public override Opcode GetOpcode() => Opcode.CALL_MULTRETURN;

	public override StatementListSyntax GetVirtual() => ReadList(@"
-- C = 0
local params
if OP_B == 0 then
	params = top - OP_A
else
	params = OP_B - 1
end

local ret_list = table_pack(
	stack[OP_A](table_unpack(stack, OP_A + 1, OP_A + params))
)

local ret_num = ret_list.n
top = OP_A + ret_num - 1
table_move(ret_list, 1, ret_num, OP_A, stack)
    ");
}

internal class CALL_MULTRET : Virtual
{
	public override Opcode GetOpcode() => Opcode.CALL_MULTRET;

	public override StatementListSyntax GetVirtual() => ReadList(@"
-- B & C = 0
local ret_list = table_pack(
	stack[OP_A](table_unpack(stack, OP_A + 1, top))
)

local ret_num = ret_list.n
top = OP_A + ret_num - 1
table_move(ret_list, 1, ret_num, OP_A, stack) 
    ");
}


internal class CALL : Virtual
{
	public override Opcode GetOpcode() => Opcode.CALL;

	public override StatementListSyntax GetVirtual() => ReadList(@"
local ret_list = table_pack(
	stack[OP_A](table_unpack(stack, OP_A + 1, OP_A + OP_B))
)

table_move(ret_list, 1, OP_C, OP_A, stack) 
    ");
}