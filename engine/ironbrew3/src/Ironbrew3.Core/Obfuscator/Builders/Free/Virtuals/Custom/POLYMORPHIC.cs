// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using System.Diagnostics;
using IronBrew3.Core.Obfuscator.Builders;
using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes;

internal class POLYMORPHIC : Virtual
{
    public override Opcode GetOpcode() => Opcode.POLYMORPHIC;
    
    public Instruction Instruction = new();
    public override StatementListSyntax GetVirtual()
    {
        
        // Todo : Make this actually good
        Debug.Assert(Instruction.VirtualRef != null, "Instruction.VirtualRef is null");
        
        var scr = $@"
pc = pc - 1;
local inst = instructions[pc];
inst[INSTRUTIONENUM_INDEX] = {Instruction.VirtualRef.Enum} -- NEW_ENUM
";
        
        return ReadList(@$"
-- POLYMORPHIC TEST {Enum}
{scr}
    ");
    }
    
}
