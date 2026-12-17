// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.OpcodeGenerators;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;
using static Loretta.CodeAnalysis.Lua.SyntaxFactory;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator;

public class AstCompiler : LuaSyntaxWalker
{
    public AstBlock CurrentBlock;
    public static int indexing = 0;
    public AstBlock Generate(StatementListSyntax ast)
    {
        CurrentBlock = new AstBlock(ast);

        Visit(ast);

        CurrentBlock.UpdateIR();

        return CurrentBlock;
    }

    public override void VisitIfStatement(IfStatementSyntax node)
    {
        IfGeneration.GenerateIfSelection(CurrentBlock, node);
        base.VisitIfStatement(node);
    }

    public override void VisitElseIfClause(ElseIfClauseSyntax node)
    {
        ElseIfGeneration.GenerateElseIfSelection(CurrentBlock, node);
        base.VisitElseIfClause(node);
    }

    public override void VisitElseClause(ElseClauseSyntax node)
    {
        ElseGeneration.GenerateElseSelection(CurrentBlock, node);
        base.VisitElseClause(node);
    }

    public override void VisitWhileStatement(WhileStatementSyntax node)
    {
        WhileGeneration.GenerateWhileSelection(CurrentBlock, node);
        base.VisitWhileStatement(node);
    }

    public override void VisitRepeatUntilStatement(RepeatUntilStatementSyntax node)
    {
        RepeatGeneration.GenerateRepeatSelection(CurrentBlock, node);
        base.VisitRepeatUntilStatement(node);
    }

    public override void VisitNumericForStatement(NumericForStatementSyntax node)
    {
        NumericForGeneration.GenerateNumericForStatement(CurrentBlock, node);
        base.VisitNumericForStatement(node);
    }

    public override void VisitGenericForStatement(GenericForStatementSyntax node)
    {
        GenericForGeneration.GenerateGenericForStatement(CurrentBlock, node);
        base.VisitGenericForStatement(node);
    }

    public override void VisitAssignmentStatement(AssignmentStatementSyntax node)
    {
        AssignmentGeneration.GenerateAssignmentStatement(CurrentBlock, node);
        base.VisitAssignmentStatement(node);
    }

    public override void VisitExpressionStatement(ExpressionStatementSyntax node)
    {
        ExpressionGeneration.GenerateExpressionStatement(CurrentBlock, node);
        base.VisitExpressionStatement(node);
    }

    public override void VisitLocalVariableDeclarationStatement(LocalVariableDeclarationStatementSyntax node)
    {
        LocalVariableGeneration.GenerateLocalVariable(CurrentBlock, node);
        base.VisitLocalVariableDeclarationStatement(node);
    }

    public override void VisitLocalFunctionDeclarationStatement(LocalFunctionDeclarationStatementSyntax node)
    {
        LocalFunctionGeneration.GenerateLocalFunction(CurrentBlock, node);
    }

    public override void VisitFunctionDeclarationStatement(FunctionDeclarationStatementSyntax node)
    {
        FunctionDeclarationGeneration.GenerateFunctionDeclaration(CurrentBlock, node);
    }


    public override void VisitReturnStatement(ReturnStatementSyntax node)
    {
        ReturnGeneration.GenerateReturnStatement(CurrentBlock, node);
        base.VisitReturnStatement(node);
    }

    public override void VisitBreakStatement(BreakStatementSyntax node)
    {
        BreakGeneration.GenerateBreakStatement(CurrentBlock, node);
        base.VisitBreakStatement(node);
    }
}