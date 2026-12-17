// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 

using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using Ironbrew3.Core.Compilation;
using Ironbrew3.Core.Compilation.IR;
using Ironbrew3.Core.Obfuscator.IR;
using Local = Ironbrew3.Core.Obfuscator.IR.Local;

namespace Ironbrew3.Core.BytecodeLibrary;

public class Reader
{
    private static readonly Encoding LuaEncoding = Encoding.GetEncoding(28591);
    
    private const int TargetLuauVersion = 0x06;

    private readonly BinaryReader _buffer;

    public Reader(BinaryReader buffer) => _buffer = buffer;

    private int ReadAnySize()
    {

        var result = 0;
        var shift = 0;
        
        byte @byte;
        do
        {
            @byte = _buffer.ReadByte();
            result |= (@byte & 127) << shift;
            shift += 7;
        } while ((@byte & 128) != 0);

        return result;
    }

    private List<T> ReadList<T>(Func<T> reader)
    {
        var list = new List<T>();
        var count = ReadAnySize();

        for (var i = 0; i < count; ++i)
        {
            list.Add(reader());
        }
        
        return list;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private byte[] ReadString() => _buffer.ReadBytes(ReadAnySize());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Constant ReadBoolean() => _buffer.ReadBoolean() ? new LuaTrue() : new LuaFalse();

    private Constant ReadConstant()
    {
        var value = _buffer.ReadByte();

        return value switch
        {
            0 => new LuaNil(),
            1 => ReadBoolean(),
            2 => new LuaDouble(_buffer.ReadDouble()),
            3 => new StringRef(ReadAnySize()),
            4 => new ImportRef((int)_buffer.ReadUInt32()),
            5 => new LuaTable(ReadList(ReadAnySize)),
            6 => new ClosureRef(ReadAnySize()),
            7 => throw new NotImplementedException("Vector"), // Vectors : Todo
            _ => throw new SerializationException("Invalid constant type")
        };
    }

    private SoftPrototype ReadPrototype(int luauVersion, List<string> stringList)
    { 
        var maxStackSize = _buffer.ReadByte();
        var numParameter = _buffer.ReadByte();
        var numUpValue = _buffer.ReadByte();
        var isVararg = _buffer.ReadByte() != 0;

        if (luauVersion >= 4)
        {
            _buffer.ReadByte(); // Flags
            var typesize = ReadAnySize();
            if (typesize != 0)
                throw new NotImplementedException();
        }

        var constantList = new List<Constant>();
        var instructionDataList = new List<uint>();
        var instructionList = new List<SoftInstruction>();
        var instructionMapping = new Dictionary<int, SoftInstruction>();
        var protoDataList = new List<int>();

        // instructions
        var iSize = ReadAnySize();
        
        for (var j = 0; j < iSize; ++j)
        {
            instructionDataList.Add(_buffer.ReadUInt32());
        }

        for (var j = 0; j < iSize; ++j)
        {
            var data = instructionDataList[j];

            var instruction = new SoftInstruction(data);

            // PC and a mapping according to the PC
            instruction.PC = j; 
            instructionMapping.Add(j-1, instruction); // to get rid of the first instruction, idk but luau does not includes it

            instructionList.Add(instruction);

            if (!instruction.IsExtended()) 
                continue;

            j++;
            
            instruction.AuxValues = new() { new AuxValue { Value = instructionDataList[j] } };
        }
        

        // constants
        var cSize2 = ReadAnySize();
        for (var j = 0; j < cSize2; ++j)
        {
            constantList.Add(ReadConstant());
        }

        // protos
        var pSize = ReadAnySize();
        for (var j = 0; j < pSize; ++j)
        {
            protoDataList.Add(ReadAnySize());
        }

        // line info
        var lineDefined = ReadAnySize();
        var debugName = new StringRef(ReadAnySize());

        var lineInfo = _buffer.ReadBoolean();
        if (lineInfo)
        {
            var lineGaplog2 = _buffer.ReadByte();

            var intervals = ((iSize - 1) >> lineGaplog2) + 1;
            var aboffset = (iSize + 3) & ~3;
            
            var lineInfoList = new List<int>();
            var absLineInfoList = new List<int>();
        
            for (var j = 0; j < iSize; ++j)
            {
                lineInfoList.Add(_buffer.ReadByte());
            }

            var lastLine = 0;
            for (var j = 0; j < intervals; ++j)
            {
                lastLine += _buffer.ReadInt32();
                absLineInfoList.Add(lastLine);
            }
        }

        // debug info
        var localVars = new List<Local>();
        var upValues = new List<StringRef>();

        var debugInfo = _buffer.ReadBoolean();
        if (debugInfo)
        {
            var sizeLocalVars = ReadAnySize();
            
            for (var j = 0; j < sizeLocalVars; ++j)
            {
                localVars.Add(new Local(
                    new StringRef(ReadAnySize()),
                    ReadAnySize(),
                    ReadAnySize(),
                    _buffer.ReadByte()
                ));
            }

            var sizeUpValues = ReadAnySize();
            
            for (var j = 0; j < sizeUpValues; ++j)
            {
                upValues.Add(new StringRef(ReadAnySize()));
            }
        }

        var proto = new SoftPrototype
        {
            MaxStackSize = maxStackSize,
            ParameterCount = numParameter,
            UpvalueCount = numUpValue,
            IsVararg = isVararg,
            ConstantList = constantList,
            InstructionList = instructionList,
            InstructionMapping = instructionMapping,
            PrototypeList = protoDataList,
            Name = debugName.Ref == 0 ? ("anonymous") : stringList[debugName.Ref - 1], 
            DebugInfo = new DebugInfo(
                lineDefined,
                debugName,
                localVars,
                upValues
            )
        };

        return proto;
    }

    public SoftModule ReadModule()
    {
        var luauVersion = _buffer.ReadByte();
        //if (luauVersion != TargetLuauVersion)
        //   throw new SerializationException($"Invalid Luau version, got {luauVersion}");

        var typesVersion = 0;
        if (luauVersion == 0)
            throw new Exception("The provided bytecode is an error message");
        else if (luauVersion < 3 || luauVersion > 6)
            throw new Exception("The version of the provided bytecode is unsupported");
        else if (luauVersion >= 4)
            typesVersion = _buffer.ReadByte();
        
        
        //Strings
        var stringList = new List<string>();
        var cSize = ReadAnySize();
        for (var i = 0; i < cSize; ++i)
        {
            stringList.Add(LuaEncoding.GetString(ReadString()));
        }

        if (typesVersion == 3)
        {
            var index = _buffer.ReadByte();
            while (index != 0)
            {
                ReadAnySize();
                index = _buffer.ReadByte();
            }
        }
        
        // Prototypes
        var prototypeList = new List<SoftPrototype>();

        var count = ReadAnySize();
        for (var i = 0; i < count; ++i)
        {
            var proto = ReadPrototype(luauVersion, stringList);
            prototypeList.Add(proto);
        }

        var entryPoint = ReadAnySize();
        return new SoftModule(
            stringList, // string
            prototypeList, // function
            entryPoint // entry point
        );
    }

}