// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.IR;

namespace Ironbrew3.Core.Compilation.IR;

public class SoftPrototype
{
    public int Size;
    public int CostModel;
    
    public List<Constant> ConstantList = new();
    public List<SoftInstruction> InstructionList = new();
    public List<int> PrototypeList = new();

    public Dictionary<int, SoftInstruction> InstructionMapping = new();
    public Dictionary<Constant, int> ConstantMapping = new();
    public Dictionary<object, int> ObjectConstantMapping = new();

    public int MaxStackSize;
    public int UpvalueCount;
    public int ParameterCount;
    public bool IsVararg;
    
    public int LineDefined;
    public string Name = "unknown";

    public bool HasLongJumps = false;
    
    public List<Local> LocalList = new();
    public List<string> UpvalueList = new();
    public DebugInfo? DebugInfo { get; set; }
    
    public string ToString(SoftModule luauModule, bool isEntry)
    {
        string functionName;
        string isVararg;
        string stringList = "";

        if (isEntry)
        {

            stringList = "StringList: (" + string.Join(", ", luauModule.StringList) + ")\n";
        }

        if (DebugInfo is not null)
        {
            functionName = DebugInfo.Name.Ref == 0 ? (isEntry ? "entry" : "anonymous") : luauModule.StringList[DebugInfo.Name.Ref - 1];
            isVararg = IsVararg ? "...)" : ")";
        }
        else
        {
            functionName = "anonymous";
            isVararg = "...)";
        }
        
        var parameters = "(";

        for (var i = 0; i < ParameterCount; i++)
        {
            parameters += $"p{i}, ";
        }

        parameters += isVararg;

        var upvals = "upvals: (";
        
        if (DebugInfo is not null)
        {
            for (var index = 0; index < DebugInfo.UpValueList.Count; index++)
            {
                var upval = DebugInfo.UpValueList[index];
                var name = upval.Ref == 0 ? $"u{index}" : luauModule.StringList[upval.Ref - 1];
            
                upvals += $"{name}";

                if (index < DebugInfo.UpValueList.Count - 1)
                {
                    upvals += ", ";
                }
            }
        }
        else
        {
            for (var index = 0; index < UpvalueCount; index++)
            {
                upvals += $"u{index}";

                if (index < UpvalueCount - 1)
                {
                    upvals += ", ";
                }
            }
        }

        upvals += ")";

        var constants = "constants: (";

        if (ConstantList is not null)
        {
            for (var index = 0; index < ConstantList.Count; index++)
            {
                var constant = ConstantList[index];

                switch (constant)
                {
                    case ClosureRef closureRef:
                        constants += "Closure";
                        break;
                    case LuaEncryptedString encryptedStringRef:
                        constants += "EncryptedString";
                        break;
                    case LuaFalse @false:
                        constants += "False";
                        break;
                    case ImportRef importRef:
                        constants += "Import";
                        break;
                    case LuaNil nil:
                        constants += "Nil";
                        break;
                    case LuaDouble number:
                        constants += number.ToString();
                        break;
                    case StringRef stringRef:
                        constants += "String";
                        break;
                    case LuaTable table:
                        constants += "Table";
                        break;
                    case LuaTrue @true:
                        constants += "True";
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(constant));
                }

                if (index < ConstantList.Count - 1)
                {
                    constants += ", ";
                }
            }
        }

        constants += ")";

        var instructions = "";

        for (var index = 0; index < InstructionList.Count; index++)
        {
            var i = InstructionList[index];

            var writeType = SoftInstruction.TypeMapping[i.Opcode].OpMode; // i.WriteOverride ??
            
            switch (writeType)
            {
                case SoftInstruction.WriteType.NONE:
                    instructions += $"\t\r\t[{index}]: Opcode: {i.Opcode} NOP Auxes: {i.AuxValues?.Count ?? 0} Enum {i.Data & 0xFF}";
                    break;
                case SoftInstruction.WriteType.A:
                    instructions += $"\t\r\t[{index}]: Opcode: {i.Opcode} A: {i.A} Auxes: {i.AuxValues?.Count ?? 0} Enum {i.Data & 0xFF}";
                    break;
                case SoftInstruction.WriteType.AB:
                    instructions += $"\t\r\t[{index}]: Opcode: {i.Opcode} A: {i.A} B: {i.B} Auxes: {i.AuxValues?.Count ?? 0} Enum {i.Data & 0xFF}";
                    break;
                case SoftInstruction.WriteType.ABC:
                    instructions += $"\t\r\t[{index}]: Opcode: {i.Opcode} A: {i.A} B: {i.B} C: {i.C} Auxes: {i.AuxValues?.Count ?? 0} Enum {i.Data & 0xFF}";
                    break;
                case SoftInstruction.WriteType.AD:
                    instructions += $"\t\r\t[{index}]: Opcode: {i.Opcode} A: {i.A} D: {i.D} Auxes: {i.AuxValues?.Count ?? 0} Enum {i.Data & 0xFF}";
                    break;
                case SoftInstruction.WriteType.E:
                    instructions += $"\t\r\t[{index}]: Opcode: {i.Opcode} E: {i.E} Auxes: {i.AuxValues?.Count ?? 0} Enum {i.Data & 0xFF}";
                    break;
                default:
                {
                    instructions += $"\t\r\t[{index}]: Opcode: {i.Opcode} UNHANDLED Auxes: {i.AuxValues?.Count ?? 0} Enum {i.Data & 0xFF}";
                    break;
                }
            }
            
            switch (i.Opcode)
            {
                case Opcode.JUMPXEQKN:
                case Opcode.JUMPXEQKS:
                case Opcode.JUMP:
                case Opcode.JUMPBACK:
                case Opcode.JUMPIF:
                case Opcode.JUMPIFNOT:
                case Opcode.FORGPREP_INEXT:
                case Opcode.FORGPREP_NEXT:
                case Opcode.FORGPREP:
                case Opcode.FORGLOOP:
                case Opcode.JUMPXEQKB:
                {
                    instructions += $" ; jumps to {index + i.D}\n";
                    break;
                }
                case Opcode.LOADB:
                {
                    if (i.C != 0)
                        instructions += $" ; jumps to {index + 1}\n";
                    else 
                        instructions += "\n";
                    
                    break;
                }
                case Opcode.JUMPX:
                {
                    instructions += $" ; jumps to {index + i.E}\n";
                    break;
                }
                default:
                { 
                    instructions += "\n";
                    break;
                }
            }

            if (i.AuxValues is not { } aux) continue;
            
            for (var index1 = 0; index1 < aux.Count; index1++)
            {
                var value = aux[index1];
                instructions += $"\t\r\t    [{index1}]: AUX Data: {value.Value} Enum {value.Value & 0xFF}\n";
            }
        }
        
        var upvaluesWrapped = upvals.Length != 10 ? upvals + '\n' : "";
        var constantsWrapped = constants.Length != 13 ? constants + '\n' : "";
        var lineDefined = DebugInfo is null ? " " : $" Line Defined: {DebugInfo.LineDefined} ";
        return @$"
{stringList}{upvaluesWrapped}{constantsWrapped}function [{functionName}]{lineDefined}{parameters}
{instructions}end";
    }  
}