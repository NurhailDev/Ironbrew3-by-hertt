// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

using IronBrew3.Core.Obfuscator.Builders;
using Ironbrew3.Core.Obfuscator.Builders.Free.Building;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.Builders.Free.Opcodes;

internal class SUPEROP : Virtual
{
    public override Opcode GetOpcode() => Opcode.SUPEROP;
    
    public List<Instruction> Instructions = new();
    public Prototype? RootPrototype = null;
    public override StatementListSyntax GetVirtual()
    {
        
        // Todo : Make this actually good
        var scr = Instructions.Aggregate("", (current, instruction) =>
        {
            var @virtual = instruction.VirtualRef?.GetVirtual();
            var code = "\ninst = instructions[pc];\npc = pc + 1;\n" + @virtual;

            code = code.Replace("OP_A", "inst[A_REGISTER]")
                .Replace("OP_B", "inst[B_REGISTER]")
                .Replace("OP_C", "inst[C_REGISTER]")
                .Replace("OP_D", "inst[D_REGISTER]")
                .Replace("auxValues", "inst[AUX_INDEX]");
            
            return current + code;
        });
        
        return ReadList(@$"
-- SUPER OP TEST {Enum}
{scr}
    ");
    }
    
}
