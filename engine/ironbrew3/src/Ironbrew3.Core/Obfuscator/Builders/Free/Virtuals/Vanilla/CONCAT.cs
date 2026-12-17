// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class CONCAT : Virtual
{
    public override Opcode GetOpcode() => Opcode.CONCAT;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local s = _IB_EMPTY_STRING_
for i = OP_B, OP_C do
	s = s .. stack[i]
end
stack[OP_A] = s
_IB_EMPTY_STRING_ = _IB_ALWAYS_EMPTY_STRING_
    ");
}

internal class CONCAT_BIG : Virtual // TODO: add later
{
    public override Opcode GetOpcode() => Opcode.CONCAT_BIG;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local start = OP_B
local finish = OP_C

while finish > start do
    local write = start
    local read = start
    while read < finish do
        stack[write] = stack[read] .. stack[read + 1]
        write = write + 1
        read = read + 2
    end
    if read == finish then
        stack[write] = stack[read]
        write = write + 1
    end
    finish = write - 1
end

stack[OP_A] = stack[start]
    ");
}

internal class CONCAT_SINGULAR : Virtual
{
    public override Opcode GetOpcode() => Opcode.CONCAT_SINGULAR;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B] .. stack[OP_B + 1]
    ");
}