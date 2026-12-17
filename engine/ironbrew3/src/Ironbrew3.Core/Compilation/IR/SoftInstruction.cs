// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.IR;

namespace Ironbrew3.Core.Compilation.IR;



public class SoftInstruction
{
    public Opcode Opcode;
    
    public int A;
    public int B;
    public int C;
    public int D;
    public int E;
    
    public int PC = 0;

    public int LineDefined;
    public int LastLineDefined;
    
    public List<AuxValue> AuxValues = [];
    public List<Constant> ConstantImports = [];

    public SoftInstruction? JumpReference;
    public List<SoftInstruction> BackReferences = [];
    public Constant? ConstantReference;
    public SoftPrototype? PrototypeReference;
    
    public bool PreprocessForLoopForFunction;
    public SoftInstruction(uint data)
    {
        Data = data;
        Opcode = (Opcode)(Data & 0xFF);

        var opcodeInfo = TypeMapping[Opcode];
        var opMode = opcodeInfo.OpMode;
        switch (opMode)
        {
            case WriteType.A:
                A = (int)((Data >> 8) & 0xFF);
                break;
            case WriteType.AB:
                A =  (int)(Data >> 8) & 0xFF;
                B =  (int)(Data >> 16) & 0xFF;
                break;
            case WriteType.ABC:
                A =  (int)(Data >> 8) & 0xFF;
                B =  (int)(Data >> 16) & 0xFF;
                C =  (int)(Data >> 24) & 0xFF;
                break;
            case WriteType.AD:
                A =  (int)(Data >> 8) & 0xFF;
                var tempD = (Data >> 16) & 0xFFFF;
                D = (int)(tempD < 0x8000 ? tempD : tempD - 0x10000);
                break;
            case WriteType.AE:
                // A = (Data >> 8) & 0xFF;
                var tempE = (Data >> 8) & 0xFFFFFF;
                E = (int)(tempE < 0x800000 ? tempE : tempE - 0x1000000);
                break;
        }
    }

    public SoftInstruction() { }

    public uint Data { get; set; }

    // todo - Move this outside SoftInst class
    public enum WriteType
    {
        NONE,
        A,
        AB,
        ABC,
        AD,
        AE,
        D,
        E
    }

    // This as well
    public enum ConstantMode
    {
        NONE,
        AUX,
        C,
        D,
        AuxImport,
        AuxBooleanLBitB1,
        AuxNumberLBit24,
        B,
        AuxNumberLBit16,
    }
    

    // AAAAlso this
    public struct OpcodeData(WriteType type, ConstantMode mode, bool aux)
    {
        public readonly WriteType OpMode = type;
        public readonly ConstantMode KMode = mode;
        public readonly bool UsesAux = aux;
    }
    
    // And this
    public static readonly Dictionary<Opcode,OpcodeData> TypeMapping = new()
    {
        { Opcode.NOP, new OpcodeData(WriteType.NONE, ConstantMode.NONE, false) },
        { Opcode.BREAK, new OpcodeData(WriteType.NONE, ConstantMode.NONE, false) },
        
        { Opcode.LOADNIL, new OpcodeData(WriteType.A, ConstantMode.NONE, false) },
        { Opcode.LOADB, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.LOADN, new OpcodeData(WriteType.AD, ConstantMode.NONE, false) },
        { Opcode.LOADK, new OpcodeData(WriteType.AD, ConstantMode.D, false) },
        
        { Opcode.MOVE, new OpcodeData(WriteType.AB, ConstantMode.NONE, false) },
        
        { Opcode.GETGLOBAL, new OpcodeData(WriteType.A, ConstantMode.AUX, true) },
        { Opcode.SETGLOBAL, new OpcodeData(WriteType.A, ConstantMode.AUX, true) },
        
        { Opcode.GETUPVAL, new OpcodeData(WriteType.AB, ConstantMode.NONE, false) },
        { Opcode.SETUPVAL, new OpcodeData(WriteType.AB, ConstantMode.NONE, false) },
        { Opcode.CLOSEUPVALS, new OpcodeData(WriteType.A, ConstantMode.NONE, false) },
        
        { Opcode.GETIMPORT, new OpcodeData(WriteType.AD, ConstantMode.AuxImport, true) },
        
        { Opcode.GETTABLE, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.SETTABLE, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.GETTABLEKS, new OpcodeData(WriteType.ABC, ConstantMode.AUX, true) },
        { Opcode.SETTABLEKS, new OpcodeData(WriteType.ABC, ConstantMode.AUX, true) },
        { Opcode.GETTABLEN, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.SETTABLEN, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        
        { Opcode.NEWCLOSURE, new OpcodeData(WriteType.AD, ConstantMode.NONE, false) },
        
        { Opcode.NAMECALL, new OpcodeData(WriteType.ABC, ConstantMode.AUX, true) },
        { Opcode.CALL, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.RETURN, new OpcodeData(WriteType.AB, ConstantMode.NONE, false) },
        { Opcode.JUMP, new OpcodeData(WriteType.AD, ConstantMode.NONE, false) },
        { Opcode.JUMPBACK, new OpcodeData(WriteType.AD, ConstantMode.NONE, false) },
        
        { Opcode.JUMPIF, new OpcodeData(WriteType.AD, ConstantMode.NONE, false) },
        { Opcode.JUMPIFNOT, new OpcodeData(WriteType.AD, ConstantMode.NONE, false) },
        
        { Opcode.JUMPIFEQ, new OpcodeData(WriteType.AD, ConstantMode.NONE, true) },
        { Opcode.JUMPIFLE, new OpcodeData(WriteType.AD, ConstantMode.NONE, true) },
        { Opcode.JUMPIFLT, new OpcodeData(WriteType.AD, ConstantMode.NONE, true) },
        { Opcode.JUMPIFNOTEQ, new OpcodeData(WriteType.AD, ConstantMode.NONE, true) },
        { Opcode.JUMPIFNOTLE, new OpcodeData(WriteType.AD, ConstantMode.NONE, true) },
        { Opcode.JUMPIFNOTLT, new OpcodeData(WriteType.AD, ConstantMode.NONE, true) },
        
        { Opcode.ADD, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.SUB, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.MUL, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.DIV, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.MOD, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.POW, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        
        { Opcode.ADDK, new OpcodeData(WriteType.ABC, ConstantMode.C, false) },
        { Opcode.SUBK, new OpcodeData(WriteType.ABC, ConstantMode.C, false) },
        { Opcode.MULK, new OpcodeData(WriteType.ABC, ConstantMode.C, false) },
        { Opcode.DIVK, new OpcodeData(WriteType.ABC, ConstantMode.C, false) },
        { Opcode.MODK, new OpcodeData(WriteType.ABC, ConstantMode.C, false) },
        { Opcode.POWK, new OpcodeData(WriteType.ABC, ConstantMode.C, false) },
        
        { Opcode.AND, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.OR, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },

        { Opcode.ANDK, new OpcodeData(WriteType.ABC, ConstantMode.C, false) },
        { Opcode.ORK, new OpcodeData(WriteType.ABC, ConstantMode.C, false) },
        
        { Opcode.CONCAT, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        
        { Opcode.NOT, new OpcodeData(WriteType.AB, ConstantMode.NONE, false) },
        { Opcode.MINUS, new OpcodeData(WriteType.AB, ConstantMode.NONE, false) },
        { Opcode.LENGTH, new OpcodeData(WriteType.AB, ConstantMode.NONE, false) },
        
        { Opcode.NEWTABLE, new OpcodeData(WriteType.AB, ConstantMode.NONE, true) },
        { Opcode.DUPTABLE, new OpcodeData(WriteType.AD, ConstantMode.D, false) },
        
        { Opcode.SETLIST, new OpcodeData(WriteType.ABC, ConstantMode.NONE, true) },
        
        { Opcode.FORNPREP, new OpcodeData(WriteType.AD, ConstantMode.NONE, false) },
        { Opcode.FORNLOOP, new OpcodeData(WriteType.AD, ConstantMode.NONE, false) },
        
        { Opcode.FORGLOOP, new OpcodeData(WriteType.AD, ConstantMode.AuxNumberLBit16, true) },
        
        { Opcode.FORGPREP_INEXT, new OpcodeData(WriteType.AD, ConstantMode.NONE, false) },
        { Opcode.FASTCALL3, new OpcodeData(WriteType.ABC, ConstantMode.AUX, true) },
        
        { Opcode.FORGPREP_NEXT, new OpcodeData(WriteType.AD, ConstantMode.NONE, false) },
        { Opcode.DEPRECATED_NEXT, new OpcodeData(WriteType.NONE, ConstantMode.NONE, false) },
        
        { Opcode.GETVARARGS, new OpcodeData(WriteType.AB, ConstantMode.NONE, false) },
        
        { Opcode.NEWCLOSURENOUPS, new OpcodeData(WriteType.AD, ConstantMode.D, false) },
        
        { Opcode.PREPVARARGS, new OpcodeData(WriteType.A, ConstantMode.NONE, false) },
        
        { Opcode.LOADKX, new OpcodeData(WriteType.A, ConstantMode.AUX, true) },
        
        { Opcode.JUMPX, new OpcodeData(WriteType.D, ConstantMode.NONE, false) },
        
        { Opcode.FASTCALL, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        
        { Opcode.COVERAGE, new OpcodeData(WriteType.D, ConstantMode.NONE, false) },
        { Opcode.CAPTURE, new OpcodeData(WriteType.AB, ConstantMode.NONE, false) },
        
        { Opcode.SUBRK, new OpcodeData(WriteType.ABC, ConstantMode.B, false) },
        { Opcode.DIVRK, new OpcodeData(WriteType.ABC, ConstantMode.B, false) },
        
        { Opcode.FASTCALL1, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.FASTCALL2, new OpcodeData(WriteType.ABC, ConstantMode.NONE, true) },
        { Opcode.FASTCALL2K, new OpcodeData(WriteType.ABC, ConstantMode.AUX, true) },
        
        { Opcode.FORGPREP, new OpcodeData(WriteType.AD, ConstantMode.NONE, false) },
        
        { Opcode.JUMPXEQKNIL, new OpcodeData(WriteType.AD, ConstantMode.AuxBooleanLBitB1, true) },
        { Opcode.JUMPXEQKB, new OpcodeData(WriteType.AD, ConstantMode.AuxBooleanLBitB1, true) },
        { Opcode.JUMPXEQKN, new OpcodeData(WriteType.AD, ConstantMode.AuxNumberLBit24, true) },
        { Opcode.JUMPXEQKS, new OpcodeData(WriteType.AD, ConstantMode.AuxNumberLBit24, true) },

        // Deprecated?
        { Opcode.IDIV, new OpcodeData(WriteType.ABC, ConstantMode.NONE, false) },
        { Opcode.IDIVK, new OpcodeData(WriteType.ABC, ConstantMode.C, false) },
    };

    public override string ToString()
    {
        var funny = AuxValues?.Count ?? 0;
        
        return TypeMapping[Opcode].OpMode switch
        {
            WriteType.NONE => $"NOP Data: {funny}",
            WriteType.A => $"{Opcode} A: {A} Data: {funny}",
            WriteType.AB => $"{Opcode} A: {A} B: {B} Data: {funny}",
            WriteType.ABC => $"{Opcode} A: {A} B: {B} C: {C} Data: {funny}",
            WriteType.AD => $"{Opcode} A: {A} D: {D} Data: {funny}",
            WriteType.AE => $"{Opcode} A: {A} E: {E} Data: {funny}",
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public bool IsExtended()
    {
        // todo : inst.UsesAux instead
        return TypeMapping[Opcode].UsesAux;
    }
}