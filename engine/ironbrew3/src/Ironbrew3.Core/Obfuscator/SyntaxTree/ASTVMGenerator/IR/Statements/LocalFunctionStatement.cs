// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class LocalFunctionStatement : MinIr
{
    public string FunctionName;
    public StatementListSyntax FunctionBody;
    public ParameterListSyntax FunctionParameters;
    public LocalFunctionStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        var localFunctionSyntax = (LocalFunctionDeclarationStatementSyntax)statement.Statement;
        FunctionName = localFunctionSyntax.Name.Name;
        FunctionBody = localFunctionSyntax.Body;
        FunctionParameters = localFunctionSyntax.Parameters;
    }
    
}