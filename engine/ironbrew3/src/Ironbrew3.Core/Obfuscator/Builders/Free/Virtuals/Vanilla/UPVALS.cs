// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class GETUPVAL : Virtual
{
    public override Opcode GetOpcode() => Opcode.GETUPVAL;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local uv = upvals[OP_B]
stack[OP_A] = uv[UPVALUESTORE_INDEX][uv[UPVALUEINDEX_INDEX]]
    ");
}

internal class SETUPVAL : Virtual
{
    public override Opcode GetOpcode() => Opcode.SETUPVAL;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local uv = upvals[OP_B]
uv[UPVALUESTORE_INDEX][uv[UPVALUEINDEX_INDEX]] = stack[OP_A]
    ");
}

internal class CLOSEUPVALS : Virtual
{
    public override Opcode GetOpcode() => Opcode.CLOSEUPVALS;

    public override StatementListSyntax GetVirtual() => ReadList(@"
for i, uv in mpairs(open_upvalues) do
	if uv[UPVALUEINDEX_INDEX] >= OP_A then
	    uv[UPVALUEVALUE_INDEX] = uv[UPVALUESTORE_INDEX][uv[UPVALUEINDEX_INDEX]]
		uv[UPVALUESTORE_INDEX] = uv
		uv[UPVALUEINDEX_INDEX] = UPVALUEVALUE_INDEX
        open_upvalues[i] = nil
    end
end
    ");
}