// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class FORNPREP : Virtual
{
    public override Opcode GetOpcode() => Opcode.FORNPREP;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local limit = stack[OP_A]
if not ttisnumber(limit) then
	local number = to_number(limit)

	if number == nil then
		exception('invalid \'for\' limit (number expected)')
	end

	stack[OP_A] = number
	limit = number
end

local step = stack[OP_A + 1]
if not ttisnumber(step) then
	local number = to_number(step)

	if number == nil then
		exception('invalid \'for\' step (number expected)')
	end

	stack[OP_A + 1] = number
	step = number
end

local index = stack[OP_A + 2]
if not ttisnumber(index) then
	local number = to_number(index)

	if number == nil then
		exception('invalid \'for\' index (number expected)')
	end

	stack[OP_A + 2] = number
	index = number
end

if step > 0 then
	if not (index <= limit) then
		pc = OP_D
	end
else
	if not (limit <= index) then
		pc = OP_D
	end
end
    ");
}

internal class FORNLOOP : Virtual
{
	public override Opcode GetOpcode() => Opcode.FORNLOOP;

	public override StatementListSyntax GetVirtual() => ReadList(@"
local limit = stack[OP_A]
local step = stack[OP_A + 1]
local index = stack[OP_A + 2] + step

stack[OP_A + 2] = index

if step > 0 then
	if index <= limit then
		pc = OP_D
	end
else
	if limit <= index then
		pc = OP_D
	end
end
    ");
}

internal class FORNLOOP_STATIC_MUTATED : Virtual
{
	public override Opcode GetOpcode() => Opcode.FORNLOOP_STATIC_MUTATED;
    
	public List<Instruction> Instructions = new();
	public override StatementListSyntax GetVirtual()
	{
		var currentpcplus = 0;
		var scr = Instructions.Aggregate("", (current, instruction) =>
		{
			var @virtual = instruction.VirtualRef?.GetVirtual();
			var code = $"\ninst = instructions[pcStart + {currentpcplus++}];\n" + @virtual;

			code = code.Replace("OP_A", "inst[A_REGISTER]")
				.Replace("OP_B", "inst[B_REGISTER]")
				.Replace("OP_C", "inst[C_REGISTER]")
				.Replace("OP_D", "inst[D_REGISTER]")
				.Replace("auxValues", "inst[AUX_INDEX]");
            
			return current + code;
		});
        
		return ReadList(@$"
-- FORNLOOP_STATIC_MUTATED {Enum}

        local pcStart, exitPos, FNM_A =
            pc,
			inst[D_REGISTER],
			inst[A_REGISTER];

        local _1 = to_number(stack[FNM_A]);
		local _2 = to_number(stack[FNM_A + 1]);
		local _3 = to_number(stack[FNM_A + 2]);
        for IB_FORNLOOP_INDEX = _3, _1, _2 do
			stack[FNM_A + 2] = IB_FORNLOOP_INDEX

            {scr}
        end
		pc = exitPos;
    ");
	}
    
}
