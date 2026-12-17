// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis.Lua;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;

public class StatementToOpcode
{
    // create a mapping from statement syntax to statement opcode
    public static readonly Dictionary<SyntaxKind, StatementOpcode> StatementOpcodeMapping = new()
    {
        { SyntaxKind.IfStatement, StatementOpcode.IfStatement }, ////
        { SyntaxKind.ElseIfClause, StatementOpcode.ElseIfStatement }, ////
        { SyntaxKind.ElseClause, StatementOpcode.ElseStatement }, ////
        { SyntaxKind.WhileStatement, StatementOpcode.WhileStatement }, ////
        { SyntaxKind.NumericForStatement, StatementOpcode.NumericalForStatement }, ////
        { SyntaxKind.GenericForStatement, StatementOpcode.GenericForStatement },
        { SyntaxKind.RepeatUntilStatement, StatementOpcode.RepeatStatement },
        { SyntaxKind.FunctionDeclarationStatement, StatementOpcode.FunctionDeclaration },
        { SyntaxKind.LocalFunctionDeclarationStatement, StatementOpcode.LocalFunctionDeclaration }, ////
        { SyntaxKind.LocalVariableDeclarationStatement, StatementOpcode.LocalVariableDeclaration }, ////
        { SyntaxKind.AssignmentStatement, StatementOpcode.AssignmentStatement }, ////
        { SyntaxKind.ReturnStatement, StatementOpcode.ReturnStatement },
        { SyntaxKind.ExpressionStatement, StatementOpcode.ExpressionStatement }, ////
        { SyntaxKind.BreakStatement, StatementOpcode.BreakStatement },
        { SyntaxKind.StatementList, StatementOpcode.StatementList },
    };
}