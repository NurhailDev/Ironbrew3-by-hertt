// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using System.Diagnostics;
using IronBrew3.Core.Obfuscator.Builders;
using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes;

internal class DECODESTRINGS : Virtual
{
	public override Opcode GetOpcode() => Opcode.DECODESTRINGS;
	public override StatementListSyntax GetVirtual()
	{
		return ReadList(@$"
for i,v in pairs(constants) do
	if typeof(constants[i]) == ""string"" then
		constants[i] = bitwise_xor_string(OP_A, constants[i])
	end
end
");
	}
    
}