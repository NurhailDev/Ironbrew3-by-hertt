// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
namespace Ironbrew3.Core.Obfuscator.IR;

public static class Runtime
{
    public enum Deserializer
    {
        A_Register,
        B_Register,
        C_Register,
        Fake_Register
    }

    public enum Operation
    {
        OpcodeDefault, /* indicates an opcode existed and must be used */ 
        ConditionalRuntimeJump, /* runtime jump to jump over already deserialised code */
        
        // DO NOT MOVE THESE ^^^^ NULL FIELDS DEFAULT TO THESE
        
        READ_UINT,
        READ_INT,
        READ_BYTE,
        
        SET_INSTRUCTIONS,
        READ_INSTRUCTION,
        SNAP_INSTRUCTION,
        SHAPE_INSTRUCTION_A,
        SHAPE_INSTRUCTION_AB,
        SHAPE_INSTRUCTION_ABC,
        SHAPE_INSTRUCTION_AD,
        SHAPE_INSTRUCTION_D,
    }
}