// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

// Todo : Add tailcall!
internal class TAILCALL : Virtual
{
    public override Opcode GetOpcode() => Opcode.TAILCALL;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local params
local Rets = 0

if OP_B == 0 then
    params = top - OP_A
else
    params = OP_B - 1
end

-- todo remember to close upvales

local ret_list = table_pack(stack[OP_A](table_unpack(stack, OP_A + 1, OP_A + params)))
for Index in pairs(ret_list) do
    if (Index > Rets) then
        Rets = Index
    end
end

do
    return Results, Rets
end
    ");
}
