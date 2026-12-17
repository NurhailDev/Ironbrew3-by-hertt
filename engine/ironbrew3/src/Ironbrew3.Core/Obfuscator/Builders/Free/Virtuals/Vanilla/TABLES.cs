// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class NEWTABLE : Virtual
{
    public override Opcode GetOpcode() => Opcode.NEWTABLE;

    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = {}
    ");
}

internal class GETTABLE : Virtual
{
    public override Opcode GetOpcode() => Opcode.GETTABLE;
    
    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B][stack[OP_C]]
    ");
}

internal class GETTABLEKS : Virtual
{
    public override Opcode GetOpcode() => Opcode.GETTABLEKS;
    
    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B][constants[auxValues[1]]]
    ");
}

internal class GETTABLEN : Virtual
{
    public override Opcode GetOpcode() => Opcode.GETTABLEN;
    
    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = stack[OP_B][OP_C]
    ");
}

internal class SETTABLE : Virtual
{
    public override Opcode GetOpcode() => Opcode.SETTABLE;
    
    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_B][stack[OP_C]] = stack[OP_A]
    ");
}

internal class SETTABLEKS : Virtual
{
    public override Opcode GetOpcode() => Opcode.SETTABLEKS;
    
    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_B][constants[auxValues[1]]] = stack[OP_A] 
    ");
}

internal class SETTABLEN : Virtual
{
    public override Opcode GetOpcode() => Opcode.SETTABLEN;
    
    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_B][OP_C] = stack[OP_A]
    ");
}