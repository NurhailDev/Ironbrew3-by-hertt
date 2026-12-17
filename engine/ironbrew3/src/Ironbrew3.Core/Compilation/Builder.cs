// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.IR;
using Ironbrew3.Core.Compilation.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua;

namespace Ironbrew3.Core.Compilation;

public class SoftModule
{
    public SoftModule(List<string> stringList, List<SoftPrototype> prototypeList, int entryPoint)
    {
        StringList = stringList;
        PrototypeList = prototypeList;
        EntryPoint = entryPoint;
    }

    public SoftModule()
    {
        StringList = new List<string>();
        PrototypeList = new List<SoftPrototype>();
    }

    public List<string> StringList;
    public List<SoftPrototype> PrototypeList;
    public int EntryPoint;
}

internal class Builder
{
    public SoftPrototype CurrentPrototype;
    public SoftInstruction CurrentInstruction;

    public Script Semantics;
    
    public IScope CurrentScope;

    public List<string> StringsList = new();
    public List<SoftPrototype> Prototypes = new();

    public bool HasLongJumps;
    private List<Jump> Jumps = new();
    
    

    // Semantics
    public void AddSemantics(Script semantics) => Semantics = semantics;

    public bool IsCurrentScope(IScope scope) => CurrentScope == scope;
    
    // Module 
    public SoftModule CreateModule(int mainProtoypeIndex) => new(StringsList, Prototypes, mainProtoypeIndex - 1);

    // idk what they do but they are necessary
    private int kMaxJumpDistance = 1 << 23;

    public bool IsJumpD(SoftInstruction instr)
    {
        var opco = instr.Opcode;
        /*
            FORGPREP_NEXT
            FORGPREP_INEXT
            FORGPREP
            JUMPXEQKNIL
            JUMPXEQKB
            JUMPXEQKN
            JUMPXEQKS
            JUMP
            JUMPBACK
            JUMPIF
            JUMPIFNOT
            JUMPIFEQ
            JUMPIFLE
            JUMPIFLT
            JUMPIFNOTEQ
            JUMPIFNOTLE
            JUMPIFNOTLT
         */
        // i love github copilot :) hope this works
        return opco is Opcode.FORGPREP_NEXT or Opcode.FORGPREP_INEXT or Opcode.FORGPREP or Opcode.JUMPXEQKNIL or Opcode.JUMPXEQKB or Opcode.JUMPXEQKN or Opcode.JUMPXEQKS or Opcode.JUMP or Opcode.JUMPBACK or Opcode.JUMPIF or Opcode.JUMPIFNOT or Opcode.JUMPIFEQ or Opcode.JUMPIFLE or Opcode.JUMPIFLT or Opcode.JUMPIFNOTEQ or Opcode.JUMPIFNOTLE or Opcode.JUMPIFNOTLT;
        
    }
    public int EmitLabel()
    {
        return CurrentPrototype.InstructionList.Count;
    }

    public bool PatchJumpD(int jumpLabel, int targetLabel)
    {
        if (jumpLabel >= CurrentPrototype.InstructionList.Count)
            throw new Exception("Jump label out of range");

        if (targetLabel > CurrentPrototype.InstructionList.Count)
            throw new Exception("Target label out of range");
        
                
        var jumpInstr = CurrentPrototype.InstructionList[jumpLabel];
        if (!IsJumpD(jumpInstr))
            throw new Exception("Jump instruction expected");
        
        var offset = targetLabel - jumpLabel - 1;

        if ((short)offset == offset)
        {
            // what tf is this for ? CurrentPrototype.InstructionList[jumpLabel] |= (ushort)(offset << 16);
        }
        else if (Math.Abs(offset) < kMaxJumpDistance)
        {
            CurrentPrototype.HasLongJumps = true; // no idea what this does
            // ^ does this dude even know anything?
        }
        else
        {
            return false;
        }
        
        jumpInstr.D = jumpLabel - targetLabel;
        return true;
    }
    
    // Prototypes
    /// <summary>
    /// Create a new SoftPrototype.
    /// </summary>
    /// <param name="functionNode"></param>
    /// <param name="parameterCount"></param>
    /// <param name="isVararg"></param>
    /// <param name="debugLine"></param>
    /// <returns>Count of the Prototype</returns>
    public int CreatePrototype(SyntaxNode functionNode, int parameterCount, bool isVararg, int debugLine)
    {
        var prototype = new SoftPrototype
        {  
            ParameterCount = parameterCount,
            IsVararg = isVararg,
            LineDefined = debugLine
        };
        
        Prototypes.Add(prototype);

        CurrentPrototype = prototype;
        CurrentScope = Semantics.GetScope(functionNode)!;

        if (CurrentScope != null)
        {
            Console.WriteLine(CurrentScope.Node.NormalizeWhitespace()!.ToFullString());
        }

        return Prototypes.Count;
    }

    /// <summary>
    /// Sets CurrentPrototype.Name = debugName.
    /// </summary>
    /// <param name="debugName"></param>
    public void AddPrototypeDebugName(string debugName) => CurrentPrototype.Name = debugName;

    public void FinalizePrototype(int maxStackSize, int upvalueCount)
    {
        CurrentPrototype.MaxStackSize = maxStackSize;
        CurrentPrototype.UpvalueCount = upvalueCount;
        
        Jumps.Clear();
        CurrentPrototype.HasLongJumps = false;
    }
    
    // Constants 
    private int AddConstant(Constant constant, object value)
    {
        CurrentPrototype.ConstantList.Add(constant);
        StringsList.Add(value.ToString()!);

        var loc = CurrentPrototype.ConstantList.Count;
        CurrentPrototype.ConstantMapping[constant] = loc;
        CurrentPrototype.ObjectConstantMapping[value] = loc;
        
        return loc;
    }
    
    public int AddConstantDouble(double value) => CurrentPrototype.ObjectConstantMapping.TryGetValue(value, out var loc) ? loc : AddConstant(new LuaDouble(value), value);

    public int AddConstantString(string value) => CurrentPrototype.ObjectConstantMapping.TryGetValue(value, out var loc) ? loc : AddConstant(new LuaString(IB3.LuaEncoding.GetBytes(value)), value);

    // Instructions
    static int GetOpLength(Opcode op)
    {
        switch (op)
        {
            case Opcode.GETGLOBAL:
            case Opcode.SETGLOBAL:
            case Opcode.GETIMPORT:
            case Opcode.GETTABLEKS:
            case Opcode.SETTABLEKS:
            case Opcode.NAMECALL:
            case Opcode.JUMPIFEQ:
            case Opcode.JUMPIFLE:
            case Opcode.JUMPIFLT:
            case Opcode.JUMPIFNOTEQ:
            case Opcode.JUMPIFNOTLE:
            case Opcode.JUMPIFNOTLT:
            case Opcode.NEWTABLE:
            case Opcode.SETLIST:
            case Opcode.FORGLOOP:
            case Opcode.LOADKX:
            case Opcode.FASTCALL2:
            case Opcode.FASTCALL2K:
            case Opcode.JUMPXEQKNIL:
            case Opcode.JUMPXEQKB:
            case Opcode.JUMPXEQKN:
            case Opcode.JUMPXEQKS:
                return 2;

            case Opcode.NOP:
            case Opcode.BREAK:
            case Opcode.LOADNIL:
            case Opcode.LOADB:
            case Opcode.LOADN:
            case Opcode.LOADK:
            case Opcode.MOVE:
            case Opcode.GETUPVAL:
            case Opcode.SETUPVAL:
            case Opcode.CLOSEUPVALS:
            case Opcode.GETTABLE:
            case Opcode.SETTABLE:
            case Opcode.GETTABLEN:
            case Opcode.SETTABLEN:
            case Opcode.NEWCLOSURE:
            case Opcode.NEWCLOSURENOUPS:
            case Opcode.CALL:
            case Opcode.RETURN:
            case Opcode.JUMP:
            case Opcode.JUMPBACK:
            case Opcode.JUMPIF:
            case Opcode.JUMPIFNOT:
            case Opcode.ADD:
            case Opcode.SUB:
            case Opcode.MUL:
            case Opcode.DIV:
            case Opcode.MOD:
            case Opcode.POW:
            case Opcode.ADDK:
            case Opcode.SUBK:
            case Opcode.MULK:
            case Opcode.DIVK:
            case Opcode.MODK:
            case Opcode.POWK:
            case Opcode.AND:
            case Opcode.OR:
            case Opcode.ANDK:
            case Opcode.ORK:
            case Opcode.CONCAT:
            case Opcode.NOT:
            case Opcode.MINUS:
            case Opcode.LENGTH:
            case Opcode.DUPTABLE:
            case Opcode.FORNPREP:
            case Opcode.FORNLOOP:
            case Opcode.FORGPREP_INEXT:
            case Opcode.FASTCALL3:
            case Opcode.FORGPREP_NEXT:
            case Opcode.DEPRECATED_NEXT:
            case Opcode.GETVARARGS:
            case Opcode.PREPVARARGS:
            case Opcode.JUMPX:
            case Opcode.FASTCALL:
            case Opcode.COVERAGE:
            case Opcode.CAPTURE:
            case Opcode.SUBRK:
            case Opcode.DIVRK:
            case Opcode.FASTCALL1:
            case Opcode.FORGPREP:
            case Opcode.JUMPLOADB:
            case Opcode.GETIMPORT_1:
            case Opcode.GETIMPORT_2:
            case Opcode.GETIMPORT_3:
            case Opcode.FORGLOOP_DEFAULT:
            case Opcode.FORGLOOP_GENERIC:
            case Opcode.FORGPREP_FUNCTION:
            case Opcode.FORGPREP_END:
            case Opcode.SETLIST_MULTRET:
            case Opcode.RETURN_MULTRET:
            case Opcode.JUMPXEQKNIL_0:
            case Opcode.JUMPXEQKNIL_1:
            case Opcode.JUMPXEQKB_0_0:
            case Opcode.JUMPXEQKB_0_1:
            case Opcode.JUMPXEQKB_1_0:
            case Opcode.JUMPXEQKB_1_1:
            case Opcode.JUMPXEQKN_0:
            case Opcode.JUMPXEQKN_1:
            case Opcode.JUMPXEQKS_0:
            case Opcode.JUMPXEQKS_1:
            case Opcode.CALL_MULTPARAMS:
            case Opcode.CALL_MULTRETURN:
            case Opcode.CALL_MULTRET:
            case Opcode.CONCAT_SINGULAR:
            case Opcode.JUMPTARGET:
            case Opcode.GETSTACK:
            case Opcode.GETENV:
            case Opcode.GETUPVALS:
            default:
                return 1;
        }
    }

    static bool IsJumpD(Opcode op)
    {
        switch (op)
        {
            case Opcode.JUMP:
            case Opcode.JUMPIF:
            case Opcode.JUMPIFNOT:
            case Opcode.JUMPIFEQ:
            case Opcode.JUMPIFLE:
            case Opcode.JUMPIFLT:
            case Opcode.JUMPIFNOTEQ:
            case Opcode.JUMPIFNOTLE:
            case Opcode.JUMPIFNOTLT:
            case Opcode.FORNPREP:
            case Opcode.FORNLOOP:
            case Opcode.FORGPREP:
            case Opcode.FORGLOOP:
            case Opcode.FORGPREP_INEXT:
            case Opcode.FORGPREP_NEXT:
            case Opcode.JUMPBACK:
            case Opcode.JUMPXEQKNIL:
            case Opcode.JUMPXEQKB:
            case Opcode.JUMPXEQKN:
            case Opcode.JUMPXEQKS:
                return true;

            default:
                return false;
        }
    }

    static bool IsSkipC(Opcode op)
    {
        return op switch
        {
            Opcode.LOADB => true,
            _ => false
        };
    }

    static bool IsFastCall(Opcode op)
    {
        switch (op)
        {
            case Opcode.FASTCALL:
            case Opcode.FASTCALL1:
            case Opcode.FASTCALL2:
            case Opcode.FASTCALL2K:
                return true;

            default:
                return false;
        }
    }

   /*static int GetJumptarget(UInt32 insn, UInt32 pc)
    {
        
    }*/
   
    
    public void EmitInstruction(Opcode opcode, (int StartLine, int LastLine) lineInformation, params int[] registers)
    {
        var instruction = new SoftInstruction
        {
            Opcode = opcode,
            LineDefined = lineInformation.StartLine,
            LastLineDefined = lineInformation.LastLine
        };
        
        switch (registers.Length)
        {
            case 1:
            {
                instruction.A = registers[0];
                break;
            }
            case 2:
            {
                instruction.A = registers[0];
                instruction.D = registers[1];
                break;
            }
            case 3:
            {
                instruction.A = registers[0];
                instruction.B = registers[1];
                instruction.C = registers[2];
                break;
            }
            default:
            {
                throw new Exception($"Out of range register amount {registers.Length}");
            }
        }

        CurrentInstruction = instruction;
        CurrentPrototype.InstructionList.Add(instruction);
    }

    public void EmitAuxData(int data)
    {
        CurrentInstruction.AuxValues.Add(new AuxValue((uint)data));
    }
    
    public void FoldJumps()
    {
        if (CurrentPrototype.HasLongJumps)
            return;

        var instructions = CurrentPrototype.InstructionList;
        
        foreach (var jump in Jumps)
        {
            var label = jump.Source;
            var instruction = instructions[label];

            var targetLabel = label + 1 + instruction.D;

            var targetInstruction = instructions[targetLabel];

            while (targetInstruction is { Opcode: Opcode.JUMP, D: > 0 })
            {
                targetLabel = label + 1 + instruction.D;
                targetInstruction = instructions[targetLabel];
            }

            if (instruction.Opcode != Opcode.JUMP || targetInstruction.Opcode != Opcode.RETURN) continue;
            
            instructions[label] = targetInstruction;
            jump.Target = targetLabel;
        }
    }

    public int GetPC() => CurrentPrototype.InstructionList.Count;
    
    
}