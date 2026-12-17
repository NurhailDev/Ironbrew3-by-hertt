// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class RETURN : Virtual
{
    public override Opcode GetOpcode() => Opcode.RETURN;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local b = OP_B - 1
local nresults

if b == -1 then
	nresults = top - OP_A + 1
else
	nresults = OP_B - 1
end

return table_unpack(stack, OP_A, OP_A + nresults - 1)
    ");
}

internal class RETURN_MULTRET : Virtual
{
    public override Opcode GetOpcode() => Opcode.RETURN_MULTRET;

    // todo
    public override StatementListSyntax GetVirtual() => ReadList(@"
    ");
}