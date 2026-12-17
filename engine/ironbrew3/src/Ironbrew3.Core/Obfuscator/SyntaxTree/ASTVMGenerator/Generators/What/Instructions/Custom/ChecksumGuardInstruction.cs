// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

// ReSharper disable once CheckNamespace
namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private StatementSyntax BuildChecksumGuard()
    {
        var shuffled = new List<string>(_rollingKeyNames);
        for (var i = shuffled.Count - 1; i > 0; i--)
        {
            var j = Roll(i + 1);
            (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
        }
        
        throw new NotImplementedException("Checksum guard generation is not implemented yet.");
    }
}
