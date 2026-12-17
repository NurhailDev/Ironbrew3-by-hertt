// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua.Syntax;
// ReSharper disable All

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;

public class NumericForStatement : MinIr
{

    public string VariableName;
    public ExpressionSyntax StartExpression;
    public ExpressionSyntax EndExpression;
    public ExpressionSyntax? StepExpression;
    public StatementListSyntax Body;

    public NumericForStatement(AstBlock root, MinAst statement) : base(root, statement)
    {
        var numericForSyntax = (NumericForStatementSyntax)statement.Statement;

        VariableName = numericForSyntax.Identifier.Name;
        StartExpression = numericForSyntax.InitialValue;
        EndExpression = numericForSyntax.FinalValue;
        StepExpression = numericForSyntax.StepValue;
        Body = numericForSyntax.Body;
    }
}