// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class LocalVariableStatement : MinIr
{
    public string VariableName;
    public EqualsValuesClauseSyntax? EqualsValue;
    public LocalVariableStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        var localVariableSyntax = (LocalVariableDeclarationStatementSyntax)statement.Statement;
        VariableName = localVariableSyntax.Names[0].Name;
        EqualsValue = localVariableSyntax.EqualsValues;
    }
}