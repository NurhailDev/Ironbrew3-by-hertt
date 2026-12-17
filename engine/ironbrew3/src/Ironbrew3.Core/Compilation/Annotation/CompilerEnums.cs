// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
namespace Ironbrew3.Core.Compilation.IR;

internal enum CaptureType
{
    Reference,
    Value,
    Upvalue
}

internal enum LoopJumpType
{
    Break,
    Continue
}