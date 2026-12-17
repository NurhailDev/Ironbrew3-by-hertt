// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis;

namespace IronBrew3.Core.Obfuscator.Builders;

public class Settings
{
    
}

internal abstract class ScriptBuilder
{
    public abstract (bool, SyntaxNode) Build(Module module);
}