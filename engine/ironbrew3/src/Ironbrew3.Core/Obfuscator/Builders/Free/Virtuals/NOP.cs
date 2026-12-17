// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes;

// ReSharper disable once InconsistentNaming
internal class NOP : Virtual
{
    public override Opcode GetOpcode() => Opcode.NOP;

    public override StatementListSyntax GetVirtual() => ReadList(@"");
}

internal class JUMPTARGET : Virtual
{
    public override Opcode GetOpcode() => Opcode.JUMPTARGET;

    public override StatementListSyntax GetVirtual() => ReadList(@"");
}