// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
// ReSharper disable InconsistentNaming

namespace Ironbrew3.Core.Obfuscator;

public enum SerializerConstant
{
    Nil,
    Boolean,
    Boolean_True,
    Boolean_False,
    Number,
    String,
    Prototype
}

public enum Deserializer
{
    Instructions,
    BasicInformation,
    Insert
}

public enum ModuleDeserializer
{
    Prototypes,
    Constants
}

public enum Register
{
    A,
    B,
    C,
    D,
    ENUM,
    AUX,
    AUX2,
    INST
}

public enum Version
{
    Free,
    FiveM
}