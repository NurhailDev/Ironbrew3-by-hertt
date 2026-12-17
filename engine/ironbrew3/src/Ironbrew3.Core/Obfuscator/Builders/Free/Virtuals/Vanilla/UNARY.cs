// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class NOT : Virtual
{
    public override Opcode GetOpcode() => Opcode.NOT;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = not stack[OP_B]
    ");
}

internal class MINUS : Virtual
{
    public override Opcode GetOpcode() => Opcode.MINUS;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = -stack[OP_B]
    ");
}

internal class LENGTH : Virtual
{
    public override Opcode GetOpcode() => Opcode.LENGTH;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = #stack[OP_B]
    ");
}