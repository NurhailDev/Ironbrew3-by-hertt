// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class GETVARARGS : Virtual
{
    public override Opcode GetOpcode() => Opcode.GETVARARGS;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local b = OP_B - 1

if b == -1 then
	b = varargs[VARARGLEN_INDEX]
	top = OP_A + b - 1
end

table_move(varargs[VARARGLIST_INDEX], 1, b, OP_A, stack)
    ");
}