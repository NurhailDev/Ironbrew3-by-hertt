// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Compilation;
using Ironbrew3.Core.Compilation.IR;

using Ironbrew3.Core.Obfuscator.IR;

namespace Ironbrew3.Core.Obfuscator.Rebuilding;

public static class Lifter
{
    /// <summary>
    /// Builds references for instructions in softPrototype.
    /// </summary>
    /// <param name="softPrototype"></param>
    public static void BuildReferences(SoftModule softModule, SoftPrototype softPrototype)
    {
        // this is for the last and first instruction to have a proper jump reference
        //softPrototype.InstructionList.Insert(0, new LuauInstruction());
        for (var index = 0; index < softPrototype.InstructionList.Count; index++)
        {
            var instruction = softPrototype.InstructionList[index];
            
            switch (instruction.Opcode)
            {
                // Constant aux instruction
                case Opcode.SETGLOBAL:
                case Opcode.GETTABLEKS:
                case Opcode.SETTABLEKS:
                case Opcode.NAMECALL:
                case Opcode.LOADKX:
                case Opcode.GETGLOBAL:
                {
                    instruction.ConstantReference = softPrototype.ConstantList[(int)instruction.AuxValues![0].Value];
                    break;
                }

                // Constant Reference B
                case Opcode.SUBRK:
                case Opcode.DIVRK:
                {
                    instruction.ConstantReference = softPrototype.ConstantList[instruction.B];
                    break;
                }
                
                // Constant Reference C
                case Opcode.ADDK:
                case Opcode.SUBK:
                case Opcode.MULK:
                case Opcode.DIVK:
                case Opcode.MODK:
                case Opcode.POWK:
                case Opcode.ANDK:
                case Opcode.ORK:
                {
                    instruction.ConstantReference = softPrototype.ConstantList[instruction.C];
                    break;
                }
                
                //Prototypes?
                case Opcode.NEWCLOSURE:
                {
                    instruction.PrototypeReference = softModule.PrototypeList[softPrototype.PrototypeList[instruction.D]];
                    break;
                }

                case Opcode.NEWCLOSURENOUPS:
                {
                    var closureRef = softPrototype.ConstantList[instruction.D];
                    if (closureRef is ClosureRef @ref)
                        instruction.PrototypeReference = softModule.PrototypeList[@ref.Ref];
                    else
                        throw new InvalidOperationException("NEWCLOSURENOUPS reference is not ClosureRef");
                        //instruction.PrototypeReference = closureRef.Ref;
                    break;
                }

                // Constant Reference D
                case Opcode.DUPTABLE:
                case Opcode.LOADK:
                {
                    
                    instruction.ConstantReference = softPrototype.ConstantList[instruction.D];
                    break;
                }

                case Opcode.GETIMPORT:
                {
                    var imports = new List<Constant>();
                    var aux = (uint)instruction.AuxValues![0].Value;
                    var count = aux >> 30;
                    var id0 = (aux >> 20) & 0x3FF;
                    
                    // K0
                    imports.Add(softPrototype.ConstantList[(int)id0]);
                    
                    switch (count)
                    {
                        case 2:
                        {
                            imports.Add(softPrototype.ConstantList[(int)((aux >> 10) & 0x3FF)]);
                            break;
                        }
                        case 3:
                        {
                            imports.Add(softPrototype.ConstantList[(int)((aux >> 10) & 0x3FF)]);
                            imports.Add(softPrototype.ConstantList[(int)((aux >> 0) & 0x3FF)]);
                            break;
                        }
                    }

                    instruction.ConstantImports = imports;
                    break;
                }

                // Jump reference C
                case Opcode.LOADB:
                {
                    var jumpReference = softPrototype.InstructionMapping[instruction.PC + instruction.C];
                    instruction.JumpReference = jumpReference;
                    jumpReference.BackReferences.Add(instruction);
                    break; 
                }
                
                // Constant/Register aux jump D instruction
                case Opcode.JUMPXEQKN:
                case Opcode.JUMPXEQKS:
                {
                    
                    var kv = instruction.AuxValues![0].Value & 0xffffff;
                    instruction.ConstantReference = softPrototype.ConstantList[(int)kv];
                    
                    var jumpReference = softPrototype.InstructionMapping[instruction.PC + instruction.D];
                    instruction.JumpReference = jumpReference;
                    jumpReference.BackReferences.Add(instruction);
                    break;
                }
                
                // Jump Reference D
                case Opcode.JUMP:
                case Opcode.JUMPBACK:
                case Opcode.JUMPIF:
                case Opcode.JUMPIFNOT:
                case Opcode.JUMPIFEQ:
                case Opcode.JUMPIFLE:
                case Opcode.JUMPIFLT:
                case Opcode.JUMPIFNOTEQ:
                case Opcode.JUMPIFNOTLE:
                case Opcode.JUMPIFNOTLT:
                case Opcode.FORGPREP_INEXT:
                case Opcode.FORGPREP_NEXT:
                case Opcode.FORGPREP:
                case Opcode.FORGLOOP:
                case Opcode.FORGLOOP_DEFAULT:
                case Opcode.FORNPREP:
                case Opcode.FORNLOOP:
                case Opcode.JUMPXEQKB:
                case Opcode.JUMPXEQKNIL:
                {
                    // only JUMPBACK has negative value, can be seperated
                    
                    var reference = softPrototype.InstructionMapping[instruction.PC + instruction.D];
                    instruction.JumpReference = reference;
                    reference.BackReferences.Add(instruction);
                    break;
                }
            }
        }
        // turn it into normal (without the first NOP instruction that we inserted lol)
        //softPrototype.InstructionList.RemoveAt(0);
    }

    public static void RemoveJunkInstructions(SoftModule softModule, SoftPrototype softPrototype)
    {
        foreach (var instruction in softPrototype.InstructionList)
        {
            switch (instruction.Opcode)
            {
                case Opcode.PREPVARARGS:
                {
                    instruction.Opcode = Opcode.JUMPTARGET;
                    break;
                }

                case Opcode.FASTCALL:
                case Opcode.FASTCALL1:
                case Opcode.FASTCALL2:
                case Opcode.FASTCALL2K:
                case Opcode.FASTCALL3:
                {
                    instruction.Opcode = Opcode.NOP;
                    break;
                }
            }
        }
    }

    public static void FixInvalidJumpReferences(SoftModule softModule, SoftPrototype softPrototype)
    {
        for (var index = 0; index < softPrototype.InstructionList.Count; index++)
        {
            var instruction = softPrototype.InstructionList[index];
            // if the opcode is JUMPTARGET, remove it
            if (instruction.Opcode == Opcode.JUMPTARGET)
            {
                softPrototype.InstructionList.RemoveAt(index);
                index--;
                continue;
            }

            switch (instruction.JumpReference?.Opcode)
            {
                // Constant/Register aux jump D instruction
                case Opcode.JUMPTARGET:
                {
                    // yikes :)
                    var reference = softPrototype.InstructionList[instruction.JumpReference!.PC + 1];
                    instruction.JumpReference = reference;
                    reference.BackReferences.Add(instruction);
                    break;
                }
            }
        }
    }
    
    public static void RebuildReferenceInstructions(SoftModule softModule, SoftPrototype softPrototype)
    {
        for (var index = 0; index < softPrototype.InstructionList.Count; index++)
        {
            var instruction = softPrototype.InstructionList[index];

            switch (instruction.Opcode)
            {
                // Constant aux instructions
                case Opcode.GETGLOBAL:
                case Opcode.SETGLOBAL:
                case Opcode.GETTABLEKS:
                case Opcode.SETTABLEKS:
                case Opcode.NAMECALL:
                case Opcode.LOADKX:
                {
                    instruction.AuxValues = new List<AuxValue>
                    {
                        new() { Value = instruction.AuxValues![0].Value }
                    };

                    break;
                }

                // Constant/Flag aux instruction
                case Opcode.GETIMPORT:
                {
                    var aux = (uint)instruction.AuxValues![0].Value;
                    var countFlag = aux >> 30;

                    var id0 = (aux >> 20) & 0x3FF;
                    instruction.AuxValues = countFlag switch
                    {
                        1 => new List<AuxValue>
                        {
                            new() { Value = 1 },
                            new() { Value = (uint)id0 }
                        },
                        2 => new List<AuxValue>
                        {
                            new() { Value = 2 },
                            new() { Value = (uint)id0 },
                            new() { Value = (uint)((aux >> 10) & 0x3FF) }
                        },
                        3 => new List<AuxValue>
                        {
                            new() { Value = 3 },
                            new() { Value = (uint)id0 },
                            new() { Value = (uint)((aux >> 10) & 0x3FF) },
                            new() { Value = (uint)((aux >> 0) & 0x3FF) }
                        },
                        _ => instruction.AuxValues
                    };

                    break;
                }

                // Constant/Register aux instruction
                case Opcode.JUMPXEQKN:
                case Opcode.JUMPXEQKS:
                {
                    var aux = instruction.AuxValues![0].Value;
                    var kv = aux & 0xffffff;
                    var isTruthy = aux >> 31;

                    instruction.AuxValues = new List<AuxValue>
                    {
                        new() { Value = kv },
                        new() { Value = isTruthy }
                    };
                    break;
                }
                
                // Flag/flag aux instruction
                case Opcode.JUMPXEQKB:
                {
                    var aux = instruction.AuxValues![0].Value;

                    instruction.AuxValues = new List<AuxValue>
                    {
                        new() { Value = aux & 1 },
                        new() { Value = aux >> 31 }
                    };
                    
                    break;
                }

                case Opcode.FORGLOOP:
                {
                    var aux = instruction.AuxValues![0].Value;
                    instruction.AuxValues = new List<AuxValue>
                    {
                        new() { Value = aux & 0xf }
                    };
                    break;
                }
                
                // CAPTURE references
                case Opcode.NEWCLOSURE:
                {
                    var deployed = instruction.PrototypeReference;
                    
                    instruction.AuxValues = new List<AuxValue> { new() { Value = (uint)deployed.UpvalueCount } };
                    
                    /*var auxValues = new List<AuxValue> { new() { Value = deployed.UpvalueCount } };

                    for (var i = 0; i < deployed.UpvalueCount; i++)
                    {
                        var capture = softPrototype.InstructionList[index + 1];

                        auxValues.Add(new AuxValue
                        {
                            Value = capture.A | (capture.B >> 8) // TODO: Test if this works
                        });
                        
                        softPrototype.InstructionList.RemoveAt(index + 1);
                    }

                    instruction.AuxValues = auxValues;*/
                    break;
                }

                // Converts to their non-dup counterpart and removes old references
                case Opcode.DUPTABLE:
                {
                    instruction.Opcode = Opcode.NEWTABLE;

                    if (!instruction.ConstantReference!.Removed)
                    {
                        instruction.ConstantReference.Removed = true;
                        softPrototype.ConstantList.Remove(instruction.ConstantReference);
                    }

                    instruction.B = 0;

                    break;
                }
                case Opcode.NEWCLOSURENOUPS:
                {
                    instruction.Opcode = Opcode.NEWCLOSURENOUPS;
                    var deployed = instruction.PrototypeReference;

                    // Todo : Remove the reference
                    /*if (!instruction.ConstantReference!.Removed)
                    {
                        instruction.ConstantReference.Removed = true;
                        softPrototype.ConstantList.Remove(instruction.ConstantReference);
                    }*/

                    var auxValues = new List<AuxValue> { new() { Value = (uint)deployed.UpvalueCount } };

                    /*for (var i = 1; i < deployed.UpvalueCount; i++)
                    {
                        var capture = softPrototype.InstructionList[index + 1];

                        auxValues.Add(new AuxValue
                        {
                            Value = (uint)(capture.A | (capture.B >> 8)) // TODO: Test if this works
                            // Update it doesnt work
                        });

                        softPrototype.InstructionList.RemoveAt(index + 1);
                    }*/

                    instruction.AuxValues = auxValues;

                    break;
                }


                // Remove unused aux instructions
                case Opcode.NEWTABLE:
                {
                    instruction.AuxValues = null;
                    break;
                }
            }
        }
    }
    
    public static void UpdateReferences(SoftModule softModule, SoftPrototype softPrototype)
    {
        for (var index = 0; index < softPrototype.InstructionList.Count; index++)
        {
            var instruction = softPrototype.InstructionList[index];
            switch (instruction.Opcode)
            {
                // Constant aux instruction
                case Opcode.GETGLOBAL:
                case Opcode.SETGLOBAL:
                case Opcode.GETTABLEKS:
                case Opcode.SETTABLEKS:
                case Opcode.NAMECALL:
                case Opcode.LOADKX:
                {
                    var constantIndex = softPrototype.ConstantList.IndexOf(instruction.ConstantReference!);

                    instruction.AuxValues![0].Value = (uint)constantIndex;

                    break;
                }
                
                // Constant Reference C
                case Opcode.ADDK:
                case Opcode.SUBK:
                case Opcode.MULK:
                case Opcode.DIVK:
                case Opcode.MODK:
                case Opcode.POWK:
                case Opcode.ANDK:
                case Opcode.ORK:
                {
                    var constantIndex = softPrototype.ConstantList.IndexOf(instruction.ConstantReference!);
                    instruction.C = constantIndex;
                    break;
                }

                case Opcode.NEWCLOSURENOUPS: // This now has prototypeRef
                case Opcode.NEWCLOSURE:
                {
                    var prototypeIndex = softModule.PrototypeList.IndexOf(instruction.PrototypeReference!);
                    instruction.D = prototypeIndex;
                    break;
                }
                
                // Constant Reference D
                case Opcode.DUPTABLE:
                {
                    if (instruction.ConstantReference!.Removed)
                        break;

                    var constantIndex = softPrototype.ConstantList.IndexOf(instruction.ConstantReference);
                    instruction.D = constantIndex;
                    break;
                }

                case Opcode.LOADK:
                {
                    var constantIndex = softPrototype.ConstantList.IndexOf(instruction.ConstantReference!);
                    instruction.D = constantIndex;
                    break;
                }

                case Opcode.GETIMPORT:
                {
                    var imports = instruction.ConstantImports!;

                    var id0Index = softPrototype.ConstantList.IndexOf(imports[0]);

                    instruction.AuxValues![1].Value = (uint)id0Index;

                    switch (instruction.AuxValues![0].Value)
                    {
                        case 2:
                        {
                            var id1Index = softPrototype.ConstantList.IndexOf(imports[1]);
                            instruction.AuxValues[2].Value = (uint)id1Index;
                            break;
                        }
                        case 3:
                        {
                            var id1Index = softPrototype.ConstantList.IndexOf(imports[1]);
                            var id2Index = softPrototype.ConstantList.IndexOf(imports[2]);
                            instruction.AuxValues[2].Value = (uint)id1Index;
                            instruction.AuxValues[3].Value = (uint)id2Index;
                            break;
                        }
                    }

                    break;
                }

                // Constant/Register aux jump D instruction
                case Opcode.JUMPXEQKN:
                case Opcode.JUMPXEQKS:
                {
                    var constantIndex = softPrototype.ConstantList.IndexOf(instruction.ConstantReference!);

                    instruction.AuxValues![0].Value = (uint)constantIndex;
                    instruction.D = softPrototype.InstructionList.IndexOf(instruction.JumpReference!);
                    break;
                }

                // Jump Reference C
                case Opcode.LOADB:
                {
                    //instruction.C = softPrototype.InstructionList.IndexOf(instruction.JumpReference!);
                    break;
                }

                // Jump Reference D
                case Opcode.JUMP:
                case Opcode.JUMPBACK:
                case Opcode.JUMPIF:
                case Opcode.FORGPREP_INEXT:
                case Opcode.FORGPREP_NEXT:
                case Opcode.FORGPREP:
                case Opcode.FORGLOOP:
                case Opcode.FORGLOOP_DEFAULT:
                case Opcode.FORNPREP:
                case Opcode.FORNLOOP:
                case Opcode.JUMPXEQKB:
                case Opcode.JUMPXEQKNIL:
                {
                    instruction.D = softPrototype.InstructionList.IndexOf(instruction.JumpReference!);
                    break;
                }
            }
        }
    }
    
    public static void ProcessInstructionsForRebuilding(SoftModule softModule, SoftPrototype softPrototype)
    {
        for (var index = 0; index < softPrototype.InstructionList.Count; index++)
        {
            var instruction = softPrototype.InstructionList[index];
            switch (instruction.Opcode)
            {
                /*case Opcode.FORGPREP_INEXT:
                case Opcode.FORGPREP_NEXT:
                {
                    instruction.Opcode = Opcode.FORGPREP_FUNCTION;
                    instruction.JumpReference!.PreprocessForLoopForFunction = true;
                    break;
                }*/
                case Opcode.FORGLOOP:
                {
                    if (!instruction.JumpReference!.PreprocessForLoopForFunction) {
                        softPrototype.InstructionList.Insert(index, new SoftInstruction());
                        softPrototype.InstructionList.Insert(index + 2, new SoftInstruction());
                        index+=2;
                    }
                    break;
                }
            }
        }
    }
}
