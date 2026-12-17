// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes;

internal class GETSTACK : Virtual
{
    public override Opcode GetOpcode() => Opcode.GETSTACK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack
    ");
}

internal class GETENV : Virtual
{
    public override Opcode GetOpcode() => Opcode.GETENV;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = env
    ");
}

internal class GETUPVALS : Virtual
{
    public override Opcode GetOpcode() => Opcode.GETUPVALS;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = upvals
    ");
}