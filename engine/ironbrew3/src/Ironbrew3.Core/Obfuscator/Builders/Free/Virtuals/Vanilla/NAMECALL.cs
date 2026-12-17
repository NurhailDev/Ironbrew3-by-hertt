// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class NAMECALL : Virtual
{
    public override Opcode GetOpcode() => Opcode.NAMECALL;

    public override StatementListSyntax GetVirtual() => ReadList(@"
-- NAMECALL
stack[OP_A + 1] = stack[OP_B]
stack[OP_A] = stack[OP_B][constants[auxValues[1]]]
    ");
}