// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class AND : Virtual
{
    public override Opcode GetOpcode() => Opcode.AND;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local value = stack[OP_B]
if (not not value) == false then
	stack[OP_A] = value
else
	stack[OP_A] = stack[OP_C] or false
end
    ");
}

internal class OR : Virtual
{
    public override Opcode GetOpcode() => Opcode.OR;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local value = stack[OP_B]
if (not not value) == true then
	stack[OP_A] = value
else
	stack[OP_A] = stack[OP_C] or false
end
    ");
}

internal class ANDK : Virtual
{
    public override Opcode GetOpcode() => Opcode.ANDK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local value = stack[OP_B]
if (not not value) == false then
	stack[OP_A] = value
else
	stack[OP_A] = constants[OP_C] or false
end
    ");
}

internal class ORK : Virtual
{
    public override Opcode GetOpcode() => Opcode.ORK;

    public override StatementListSyntax GetVirtual() => ReadList(@"
local value = stack[OP_B]
if (not not value) == true then
	stack[OP_A] = value
else
	stack[OP_A] = constants[OP_C] or false
end
    ");
}