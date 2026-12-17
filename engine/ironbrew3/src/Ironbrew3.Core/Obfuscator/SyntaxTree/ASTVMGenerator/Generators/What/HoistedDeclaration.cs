// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public partial class AstVmGenerator
{
    private LocalVariableDeclarationStatementSyntax? BuildHoistedDeclaration(List<MinAst> instructions)
    {
        var names = new List<string>();

        foreach (var ins in instructions)
        {
            switch (ins.StatementOpcode)
            {
                case StatementOpcode.LocalVariableDeclaration:
                    var lvd = (LocalVariableDeclarationStatementSyntax)ins.Statement;
                    foreach (var declName in lvd.Names)
                        names.Add(declName.IdentifierName.ToString());
                    break;

                case StatementOpcode.LocalFunctionDeclaration:
                    var lfd = (LocalFunctionDeclarationStatementSyntax)ins.Statement;
                    names.Add(lfd.Name.ToString());
                    break;

                case StatementOpcode.NumericalForStatement:
                    var nfs = (NumericForStatementSyntax)ins.Statement;
                    names.Add(nfs.Identifier.ToString());
                    names.Add(ForVarPrefix      + ins.Index);
                    names.Add(ForLimPrefix      + ins.Index);
                    names.Add(ForStpPrefix      + ins.Index);
                    names.Add(ForInitFlagPrefix + ins.Index);
                    break;

                case StatementOpcode.RepeatStatement:
                    names.Add(RepeatFlagPrefix + ins.Index);
                    break;

                case StatementOpcode.GenericForStatement:
                    var gfs = (GenericForStatementSyntax)ins.Statement;
                    foreach (var id in gfs.Identifiers) names.Add(id.ToString());
                    names.Add(GenericForFnPrefix    + ins.Index);
                    names.Add(GenericForStatePrefix + ins.Index);
                    names.Add(GenericForVarPrefix   + ins.Index);
                    names.Add(GenericForFlagPrefix  + ins.Index);
                    break;
            }
        }

        if (names.Count == 0) 
            return null;

        var seen = new HashSet<string>();
        var unique = names.Where(n => seen.Add(n)).ToList();

        var declNames = unique.Select(n => LocalDeclarationName(IdentifierName(n)));
        return LocalVariableDeclarationStatement(SeparatedList(declNames), null);
    }
}