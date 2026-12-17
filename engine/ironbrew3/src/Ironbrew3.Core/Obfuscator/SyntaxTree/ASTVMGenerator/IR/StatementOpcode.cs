// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;

public enum StatementOpcode
{
    IfStatement,
    ElseIfStatement,
    ElseStatement,
    WhileStatement,
    NumericalForStatement,
    GenericForStatement,
    RepeatStatement,
    FunctionDeclaration,
    LocalFunctionDeclaration,
    LocalVariableDeclaration,
    AssignmentStatement,
    ReturnStatement,
    ExpressionStatement,
    BreakStatement,
    JumpStatement,
    StatementList, // ONLY USED FOR ROOT
}