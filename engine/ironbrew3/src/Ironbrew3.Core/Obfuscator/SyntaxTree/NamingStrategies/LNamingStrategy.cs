// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using System.Text;
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Experimental.Minifying;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.NamingStrategies;

public static partial class CustomNamingStrategies
{
    /// <summary>
    /// Creates an unused variable name (L_001...) from the slot and scope.
    /// </summary>
    /// <param name="slot"></param>
    /// <param name="scopes"></param>
    /// <returns>A variable name corresponding to the slot.</returns>
    /// <exception cref="Exception"></exception>
    public static string LNamingStrategy(int slot, IEnumerable<IScope> scopes)
    {
        var name = new StringBuilder();
        name.Append("L_").Append(slot);

        var prefixes = 0;
        var unavailableNames = MinifyingUtils.GetUnavailableNames(scopes);
        while (prefixes <= 5)
        {
            var strName = name.ToString();
            if (!unavailableNames.Contains(strName))
                return strName;
            name.Insert(2, '_');
            prefixes++;
        }
        throw new Exception($"Code has too many variables named {name.Remove(2, prefixes)} with '_'s after the 'L_'.");
    }
}