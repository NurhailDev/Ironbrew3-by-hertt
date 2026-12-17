// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class NEWCLOSURE : Virtual
{
	public override Opcode GetOpcode() => Opcode.NEWCLOSURE;

	public override StatementListSyntax GetVirtual() => ReadList(@"
local newPrototype = module[PROTOLIST_INDEX][OP_D];
local upvalues = {};

local upvalueCount = auxValues[1]

stack[OP_A] = wrapClosure(module, newPrototype, upvalues);
for i = 1, upvalueCount do
	local pseudo = instructions[pc];
	local type = pseudo[A_REGISTER];

	pc = pc + 1
	
	--TODO: make this use binary search + more randomized
	if type == 0 then
        local upvalue = {
           [UPVALUEVALUE_INDEX] = stack[pseudo[B_REGISTER]],
           [UPVALUEINDEX_INDEX] = UPVALUEVALUE_INDEX
        }
        upvalue[UPVALUESTORE_INDEX] = upvalue;
        upvalues[i] = upvalue;
	elseif type == 1 then
		local index = pseudo[B_REGISTER];
		local prev = open_upvalues[index];
		if prev == nil then
			prev = {
				[UPVALUEINDEX_INDEX] = index,
				[UPVALUESTORE_INDEX] = stack
			};
			open_upvalues[index] = prev;
		end;
		upvalues[i] = prev;
	elseif type == 2 then
		upvalues[i] = upvals[pseudo[B_REGISTER] + 1];
	end;
end;
    ");
}

internal class NEWCLOSURENOUPS : Virtual
{
	public override Opcode GetOpcode() => Opcode.NEWCLOSURENOUPS;

	public override StatementListSyntax GetVirtual() => ReadList(@"
-- NEWCLOSURENOUPS
local newPrototype = module[PROTOLIST_INDEX][OP_D];
local upvalues = {};

local upvalueCount = auxValues[1]

stack[OP_A] = wrapClosure(module, newPrototype, upvalues);
for i = 1, upvalueCount do
	local pseudo = instructions[pc];
	local type = pseudo[A_REGISTER];

	pc = pc + 1
	if type == 0 then
        local upvalue = {
           [UPVALUEVALUE_INDEX] = stack[pseudo[B_REGISTER]],
           [UPVALUEINDEX_INDEX] = UPVALUEVALUE_INDEX
        }
        upvalue[UPVALUESTORE_INDEX] = upvalue;
        upvalues[i] = upvalue;
	elseif type == 1 then
		local index = pseudo[B_REGISTER];
		local prev = open_upvalues[index];
		if prev == nil then
			prev = {
				[UPVALUEINDEX_INDEX] = index,
				[UPVALUESTORE_INDEX] = stack
			};
			open_upvalues[index] = prev;
		end;
		upvalues[i] = prev;
	elseif type == 2 then
		upvalues[i] = upvals[pseudo[B_REGISTER] + 1];
	end;
end;
    ");
}