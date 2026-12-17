// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class GETGLOBAL : Virtual
{
    public override Opcode GetOpcode() => Opcode.GETGLOBAL;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = env[constants[OP_D]]
    ");
}

internal class SETGLOBAL : Virtual
{
    public override Opcode GetOpcode() => Opcode.SETGLOBAL;

    public override StatementListSyntax GetVirtual() => ReadList(@"
env[constants[OP_D]] = stack[OP_A]
    ");
}