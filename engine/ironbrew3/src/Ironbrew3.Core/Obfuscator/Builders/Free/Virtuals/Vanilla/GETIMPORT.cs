// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes.Vanilla;

internal class GETIMPORT : Virtual
{
    public override Opcode GetOpcode() => Opcode.GETIMPORT;
    
    public override StatementListSyntax GetVirtual() => ReadList(@"
local count = inst.KC
local k0 = inst.K0
local import = env[k0]
if count == 1 then
	stack[OP_A] = import
elseif count == 2 then
	stack[OP_A] = import[inst.K1]
elseif count == 3 then
	stack[OP_A] = import[inst.K1][inst.K2]
end
    ");
}

internal class GETIMPORT_1 : Virtual
{
    public override Opcode GetOpcode() => Opcode.GETIMPORT_1;
    
    public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = env[constants[auxValues[1]]]
    ");
}

internal class GETIMPORT_2 : Virtual
{
	public override Opcode GetOpcode() => Opcode.GETIMPORT_2;
    
	public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = env[constants[auxValues[1]]][constants[auxValues[2]]]
    ");
}

internal class GETIMPORT_3 : Virtual
{
	public override Opcode GetOpcode() => Opcode.GETIMPORT_3;

	public override StatementListSyntax GetVirtual() => ReadList(@"
stack[OP_A] = env[constants[auxValues[1]]][constants[auxValues[2]]][constants[auxValues[3]]]
    ");
}