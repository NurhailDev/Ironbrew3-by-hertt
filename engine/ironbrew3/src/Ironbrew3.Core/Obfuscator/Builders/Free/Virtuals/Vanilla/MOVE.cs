// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class MOVE : Virtual
{
    public override Opcode GetOpcode() => Opcode.MOVE;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B]
    ");
}

internal class MOVE_MULTI : Virtual
{
    public override Opcode GetOpcode() => Opcode.MOVE_MULTI;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B]
    ");
}