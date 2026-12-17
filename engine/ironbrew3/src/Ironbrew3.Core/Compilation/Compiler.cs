// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Ironbrew3.Core.Compilation.ValueTracking;

using Ironbrew3.Core.Obfuscator.IR;
using Ironbrew3.Core.Compilation.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;

// ReSharper disable ConvertToUsingDeclaration

namespace Ironbrew3.Core.Compilation;


internal partial class Compiler
{
    /* I DONT KNOW WHAT THIS IS */
    private void PatchJumps(List<int>elseJump, int elseLabel)
    {
        foreach(int jmp in elseJump)
            Builder.PatchJumpD(jmp, elseLabel);
    }
    private void PatchLoopJumps(SyntaxNode node, int oldJumps, int endLabel, int contLabel)
    {
        //LUAU_ASSERT(oldJumps <= LoopJumps.Count);
        
        for (var i = oldJumps; i < LoopJumps.Count; ++i)
        {
            var lj = LoopJumps[i];

            switch (lj.Type)
            {
                case LoopJumpType.Break:
                    PatchJump(node, lj.Label, endLabel);
                    break;

                case LoopJumpType.Continue:
                    PatchJump(node, lj.Label, contLabel);
                    break;

                default:
                    throw new InvalidOperationException();
            }
        }
    }
    
    /* Expressions */

    private void CompileTableConstructorExpression(TableConstructorExpressionSyntax tableConstructor, int target, bool targetTemp)
    {
        Builder.EmitInstruction(Opcode.NEWTABLE, GetLineInformation(tableConstructor), target);
        
        if (tableConstructor.Fields.Count == 0)
        {
            return;
        }
        
        var multRet = false;

        foreach (var field in tableConstructor.Fields)
        {
            switch (field)
            {
                case ExpressionKeyedTableFieldSyntax expressionKeyedTableField:
                {
                    break;
                }
                case IdentifierKeyedTableFieldSyntax identifierKeyedTableField:
                {
                    break;
                }
                case UnkeyedTableFieldSyntax unkeyedTableField:
                {
                    break;
                }
            }        
        }
    }
    
    private void CompileAnonymousFunctionExpression(SyntaxNode anonymousFunction, int target)
    {
        using (var scope = new RegisterScope(this))
        {
            var index = Functions.IndexOf(anonymousFunction);
            var functionScope = Semantics.GetScope(anonymousFunction);
            
            Captures.Clear();

            foreach (var variable in functionScope!.ReferencedVariables)
            {
                var localRegister = GetLocalRegister(variable);

                if (localRegister != -1)
                {
                    Captures.Add(new Capture(variable.WriteLocations.Any() ? CaptureType.Reference : CaptureType.Value, localRegister));
                }
                else
                {
                    Captures.Add(new Capture(CaptureType.Upvalue, GetUpvalue(variable)));
                }
            }

            // Iff closure has no upvalues, we can use a more optimised opcode
            if (Captures.Count == 0)
            {
                Builder.EmitInstruction(Opcode.NEWCLOSURENOUPS, GetLineInformation(anonymousFunction), target, index);   
            }
            else
            {
                Builder.EmitInstruction(Opcode.NEWCLOSURE, GetLineInformation(anonymousFunction), target, index, Captures.Count);   
            }

            foreach (var capture in Captures)
            {
                Builder.EmitInstruction(Opcode.CAPTURE, GetLineInformation(anonymousFunction), (int)capture.Type, capture.Data);
            }
        }
    }
    
    private void CompileElementAccessExpression(ElementAccessExpressionSyntax elementAccess, int target)
    {
        using (var scope = new RegisterScope(this))
        {
            if (elementAccess.KeyExpression is LiteralExpressionSyntax literalExpression)
            {
                switch (literalExpression.Kind())
                {
                    case SyntaxKind.NumericalLiteralExpression when literalExpression.Token.Value is double x and >= 1 and <= 256 && Math.Floor(x) == x:
                    {
                        var register = CompileExpressionAuto(elementAccess.Expression);
                        
                        Builder.EmitInstruction(Opcode.GETTABLEN, GetLineInformation(elementAccess), target, register, (int)x);
                        break;
                    }
                    case SyntaxKind.StringLiteralExpression:
                    {
                        var constantId = Builder.AddConstantString((string)literalExpression.Token.Value!);
                        var register = CompileExpressionAuto(elementAccess.Expression);
                        
                        Builder.EmitInstruction(Opcode.GETTABLEKS, GetLineInformation(elementAccess), target, register, constantId);
                        break;
                    }
                }

                return;
            }

            var tableRegister = CompileExpressionAuto(elementAccess.Expression);
            var tableIndex = CompileExpressionAuto(elementAccess.KeyExpression);
            
            Builder.EmitInstruction(Opcode.GETTABLE, GetLineInformation(elementAccess), target, tableRegister, tableIndex);
        }
    }
    
    private void CompileMemberAccessExpression(MemberAccessExpressionSyntax memberAccess, int target)
    {
        using (var scope = new RegisterScope(this))
        {
            var register = CompileExpressionAuto(memberAccess.Expression);
            var constantId = Builder.AddConstantString(memberAccess.MemberName.Text);
            
            Builder.EmitInstruction(Opcode.GETTABLEKS, GetLineInformation(memberAccess), target, register, constantId);
        }
    }
    
    /* Method calls add an additional argument for `self` so we increase the argument count by 1  */ 
    private void CompileMethodCallExpression(MethodCallExpressionSyntax methodCall, int target, int targetCount, bool targetTop = false, bool multRet = false)
    {
        var lineInformation = GetLineInformation(methodCall);

        var argumentCount = methodCall.Argument is ExpressionListFunctionArgumentSyntax exprList ? exprList.Expressions.Count + 1 : 1;

        using (var scope = new RegisterScope(this))
        {
            var registerCount = Math.Max(argumentCount + 1, targetCount);
            var selfRegister = registerCount;
            
            CompileExpressionTempTop(methodCall.Expression, selfRegister);
            
            var multCall = false;

            switch (methodCall.Argument)
            {
                case ExpressionListFunctionArgumentSyntax expressionListArgument:
                {
                    var expressions = expressionListArgument.Expressions;
                    var last = expressions.Last();
                
                    for (var i = 0; i < expressions.Count; i++)
                    {
                        var expression = expressions[i];

                        if (last == expression)
                        {
                            multCall = CompileExpressionTempMultRet(expression, registerCount + i + 1);
                        }
                        else
                        {
                            CompileExpressionTempTop(expression, registerCount + i + 1);
                        }
                    }
                    break;
                }
                /* Optimises in the case that a different type of argument is used that isn't multcall */
                case StringFunctionArgumentSyntax stringArgument:
                {
                    CompileExpressionTempTop(stringArgument.Expression, registerCount + 2);
                    break;
                }
                case TableConstructorFunctionArgumentSyntax tableConstructorArgument:
                {
                    CompileExpressionTempTop(tableConstructorArgument.TableConstructor, registerCount + 2);
                    break;
                }
            }

            var constantId = Builder.AddConstantString(methodCall.Identifier.Text);
            
            Builder.EmitInstruction(Opcode.NAMECALL, GetLineInformation(methodCall.Expression), registerCount, selfRegister, constantId);
            Builder.EmitInstruction(Opcode.CALL, lineInformation, registerCount, multCall ? 0 : argumentCount + 1, multRet ? 0 : targetCount + 1);

            if (!targetTop)
            {
                for (var i = 0; i < targetCount; i++)
                {
                    Builder.EmitInstruction(Opcode.MOVE, lineInformation, target + i, registerCount + i);
                }
            }
        }
    }
    
    /* Function calls don't add an additional argument for `self` so we don't increase the argument count by 1  */ 
    private void CompileFunctionCallExpression(FunctionCallExpressionSyntax functionCall, int target, int targetCount, bool targetTop = false, bool multRet = false)
    {
        var lineInformation = GetLineInformation(functionCall);

        var argumentCount = functionCall.Argument is ExpressionListFunctionArgumentSyntax exprList ? exprList.Expressions.Count : 1;

        using (var scope = new RegisterScope(this))
        {
            var registerCount = Math.Max(argumentCount + 1, targetCount);

            var multCall = false;

            switch (functionCall.Argument)
            {
                case ExpressionListFunctionArgumentSyntax expressionListArgument:
                {
                    var expressions = expressionListArgument.Expressions;
                    if (expressions.Count == 0)
                        return; // NO EXPRESSIONS
                    var last = expressions.Last();
                
                    for (var i = 0; i < expressions.Count; i++)
                    {
                        var expression = expressions[i];

                        if (last == expression)
                        {
                            multCall = CompileExpressionTempMultRet(expression, registerCount + i + 1);
                        }
                        else
                        {
                            CompileExpressionTempTop(expression, registerCount + i + 1);
                        }
                    }
                    break;
                }
                /* Optimises in the case that a different type of argument is used that isn't multcall */
                case StringFunctionArgumentSyntax stringArgument:
                {
                    CompileExpressionTempTop(stringArgument.Expression, registerCount + 2);
                    break;
                }
                case TableConstructorFunctionArgumentSyntax tableConstructorArgument:
                {
                    CompileExpressionTempTop(tableConstructorArgument.TableConstructor, registerCount + 2);
                    break;
                }
            }
            
            Builder.EmitInstruction(Opcode.CALL, lineInformation, registerCount, multCall ? 0 : argumentCount + 1, multRet ? 0 : targetCount + 1);

            if (!targetTop)
            {
                for (var i = 0; i < targetCount; i++)
                {
                    Builder.EmitInstruction(Opcode.MOVE, lineInformation, target + i, registerCount + i);
                }
            }
        }
    }

    private void CompileCallExpression(ExpressionSyntax call, int target, int targetCount, bool targetTop = false, bool multRet = false)
    {
        switch (call)
        {
            case FunctionCallExpressionSyntax functionCallExpression:
            {
                CompileFunctionCallExpression(functionCallExpression, target, targetCount, targetTop, multRet);
                break;
            }
            case MethodCallExpressionSyntax methodCallExpression:
            {
                CompileMethodCallExpression(methodCallExpression, target, targetCount, targetTop, multRet);
                break;
            }
        }
    }
    
    private void CompileVarargExpression(VarArgExpressionSyntax vararg, int target, int targetCount, bool multRet = false)
    {
        Builder.EmitInstruction(Opcode.PREPVARARGS, GetLineInformation(vararg), target, multRet ? 0 : targetCount + 1);
    }
    
    private void CompileExpression(ExpressionSyntax expression, int target, bool targetTemp = false)
    {
        switch (expression)
        {
            case ParenthesizedExpressionSyntax parenthesizedExpression:
            {
                CompileExpression(parenthesizedExpression.Expression, target, targetTemp);
                break;
            }
            case LiteralExpressionSyntax literalExpression:
            {
                switch (literalExpression.Kind())
                {
                    case SyntaxKind.NilLiteralExpression:
                    {
                        Builder.EmitInstruction(Opcode.LOADNIL, GetLineInformation(literalExpression), target);
                        break;
                    }
                    case SyntaxKind.TrueLiteralExpression:
                    {
                        Builder.EmitInstruction(Opcode.LOADB, GetLineInformation(literalExpression), target, 1);
                        break;
                    }
                    case SyntaxKind.FalseLiteralExpression:
                    {
                        Builder.EmitInstruction(Opcode.LOADB, GetLineInformation(literalExpression), target, 0);
                        break;
                    }
                    case SyntaxKind.StringLiteralExpression:
                    {
                        Builder.EmitInstruction(Opcode.LOADK, GetLineInformation(literalExpression), target, Builder.AddConstantString((string)literalExpression.Token.Value!));
                        break;
                    }
                    // Double number (default Lua number)
                    case SyntaxKind.NumericalLiteralExpression when literalExpression.Token.Value is double d:
                    {
                        Builder.EmitInstruction(Opcode.LOADK, GetLineInformation(literalExpression), target, Builder.AddConstantDouble(d));
                        break;
                    }
                }
                break;
            }
            case IdentifierNameSyntax identifierName:
            {
                var variable = Semantics.GetVariable(identifierName);
                
                

                switch (variable!.Kind)
                {
                    case VariableKind.Local:
                    case VariableKind.Iteration:
                    case VariableKind.Parameter:
                    {
                        if (variable.CapturingScopes.Count() == 1 && Builder.IsCurrentScope(Builder.CurrentScope))
                        {
                            
                        }
                        else
                        {
                            
                        }
                        
                        break;
                    }
                    case VariableKind.Global:
                    {
                        break;
                    }
                    default:
                        break;
                }
      
                break;
            }
            case VarArgExpressionSyntax varArgExpression:
            {
                CompileVarargExpression(varArgExpression, target, 1);
                break;
            }
            case FunctionCallExpressionSyntax:
            case MethodCallExpressionSyntax:
            {
                if (targetTemp && target == RegisterTop - 1)
                {
                    CompileCallExpression(expression, target, 1, true);
                }
                else
                {
                    CompileCallExpression(expression, target, 1);
                }
                break;
            }
            case MemberAccessExpressionSyntax memberAccessExpression:
            {
                CompileMemberAccessExpression(memberAccessExpression, target);
                break;
            }
            case ElementAccessExpressionSyntax elementAccessExpression:
            {
                CompileElementAccessExpression(elementAccessExpression, target);
                break;
            }
            case AnonymousFunctionExpressionSyntax anonymousFunctionExpression:
            {
                CompileAnonymousFunctionExpression(anonymousFunctionExpression, target);
                break;
            }
            case TableConstructorExpressionSyntax tableConstructorExpression:
            {
                break;
            }
            default:
            {
                throw new Exception($"Unsupported expression: {expression.Kind()}");
            }
        }
    }

    private Opcode GetJumpOpCompare(BinaryExpressionSyntax op, bool not_ = false)
    {
        switch (op.Kind())
        {
            case SyntaxKind.NotEqualsExpression:
                return not_ ? Opcode.JUMPIFEQ : Opcode.JUMPIFNOTEQ;

            case SyntaxKind.EqualsExpression:
                return not_ ? Opcode.JUMPIFNOTEQ : Opcode.JUMPIFEQ;

            case SyntaxKind.LessThanExpression:
            case SyntaxKind.GreaterThanExpression:
                return not_ ? Opcode.JUMPIFNOTLT : Opcode.JUMPIFLT;

            case SyntaxKind.LessThanEqualsToken:
            case SyntaxKind.GreaterThanEqualsToken:
                return not_ ? Opcode.JUMPIFNOTLE : Opcode.JUMPIFLE;

            default:
                // print("Unexpected binary operation", op.Kind())
                Console.WriteLine($"Unexpected binary operation {op.Kind()}");
                return Opcode.NOP;
        }
    }

    private void CompileLuaValueUse(LiteralExpressionSyntax value, int reg, bool set)
    {
        
    }
    
    
    private int CompileCompareJump(BinaryExpressionSyntax node, bool not_ = false)
    {
        var isEq = node.Kind() == SyntaxKind.EqualsEqualsToken || node.Kind() == SyntaxKind.NotEqualsExpression;
        
        var left = node.Left;
        var right = node.Right;
        var tempLeft = node.Left;
        
        var regScope = new RegisterScope(this);
        
        var operandIsConstant = right is LiteralExpressionSyntax;
        if (isEq && !operandIsConstant)
        {
            operandIsConstant = left is LiteralExpressionSyntax;
            if (operandIsConstant)
            {
                left = right;
                right = tempLeft;
            }
        }

        var rl = CompileExpressionAuto(left); // CompileExpressionAuto(left, regScope); 
        if (isEq && operandIsConstant)
        {
            // get the constant from the right side
            // LOP_JUMPXEQKNIL LOP_JUMPXEQKB LOP_JUMPXEQKN LOP_JUMPXEQKS
            
            
            var jumpLabel = Builder.EmitLabel();
            
            
            // this is not being used for now :)
            
            
            return jumpLabel;
        }
        else
        {
            var opc = GetJumpOpCompare(node, not_);

            var rr = CompileExpressionAuto(right); // CompileExpressionAuto(right, regScope); 

            var jumpLabel = Builder.EmitLabel();
            
            if (node.Kind() == SyntaxKind.GreaterThanExpression || node.Kind() == SyntaxKind.GreaterThanEqualsToken)
            {
                Builder.EmitInstruction(opc, GetLineInformation(node), rr, 0);
                Builder.EmitAuxData(rl);
            }
            else
            {
                Builder.EmitInstruction(opc, GetLineInformation(node), rl, 0);
                Builder.EmitAuxData(rr);
            }
            return jumpLabel;
        }

    }

    private List<int> CompileConditionValue(ExpressionSyntax node, int? target, List<int> skipJump, bool onlyTruth)
    {
        int pos;
        int jump;
        BinaryExpressionSyntax expr;
        // check the operation
        switch (node.Kind())
        {
            case SyntaxKind.LogicalAndExpression:
            case SyntaxKind.LogicalOrExpression:
            {
                expr = (BinaryExpressionSyntax)node;
                if (expr.IsKind(SyntaxKind.LogicalAndExpression))
                {
                    if (onlyTruth)
                    {
                        List<int> elseJump = new();
                        elseJump = CompileConditionValue(expr.Left, null, elseJump, !onlyTruth);

                        skipJump = CompileConditionValue(expr.Right, target, skipJump, onlyTruth);

                        var elseLabel = Builder.EmitLabel();

                        PatchJumps(elseJump, elseLabel);

                    }
                }
                else
                {
                    // we need to compute the left hand side first; note that we will jump to skipJump if we know the answer
                    skipJump = CompileConditionValue(expr.Left, target, skipJump, onlyTruth);

                    // we will fall through if computing the left hand didn't give us an "interesting" result
                    // we still use compileConditionValue to recursively optimize any and/or/compare statements
                    skipJump = CompileConditionValue(expr.Right, target, skipJump, onlyTruth);
                }

                break;
            }

            case SyntaxKind.NotEqualsExpression:
            case SyntaxKind.EqualsExpression:
            case SyntaxKind.LessThanExpression:
            case SyntaxKind.LessThanEqualsToken:
            case SyntaxKind.GreaterThanExpression:
            case SyntaxKind.GreaterThanEqualsToken:
            {
                expr = (BinaryExpressionSyntax)node;
                if (target > 0 || target != null)
                {
                    // since target is a temp register, we'll initialize it to 1, and then jump if the comparison is true
                    // if the comparison is false, we'll fallthrough and target will still be 1 but target has unspecified value for falsy results
                    // when we only care about falsy values instead of truthy values, the process is the same but with flipped conditionals
                    Builder.EmitInstruction(Opcode.LOADB, GetLineInformation(node), onlyTruth ? 1 : 0, 0);
                }

                var jumpLabel = CompileCompareJump(expr, /* not= */ !onlyTruth);

                skipJump.Add(jumpLabel);
                break;
            }
                

            // fall-through to default path below
            default: break;
        }
        
        // Someone check this one later
        if (node.Kind() is SyntaxKind.UnaryMinusExpression || node.Kind() is SyntaxKind.LogicalNotExpression)
        {
            // if we *do* need to compute the target, we'd have to inject "not" ops on every return path
            // this is possible but cumbersome; so for now we only optimize not expression when we *don't* need the value
            if (target == 0 || target == null)
            {
                var expr2 = (UnaryExpressionSyntax)node;
                skipJump = CompileConditionValue(expr2, target, skipJump, !onlyTruth);
                return skipJump;
            }
        }
        
        if (node.Kind() is SyntaxKind.ParenthesizedExpression)
        {
            var expr2 = (ParenthesizedExpressionSyntax)node;
            skipJump = CompileConditionValue(expr2, target, skipJump, !onlyTruth);
        }

        RegisterScope rs = new RegisterScope(this);
        int reg;

        if (target > 0 || target != null)
        {
            reg = (int)target;
            CompileExpressionTemp(node, reg);
        }
        else
        {
            reg = CompileExpressionAuto(node);
        }
        
        skipJump.Add(Builder.EmitLabel());
        Builder.EmitInstruction(onlyTruth? Opcode.JUMPIF : Opcode.JUMPIFNOT, GetLineInformation(node), reg, 0);
        return skipJump;

    }

    /* Statements */

    private void CompileElseClause(ElseClauseSyntax elseClause)
    {
        
    }
    
    private void CompileElseIfClause(ElseIfClauseSyntax elseifClause)
    {
            
    }
    
    private void CompileIfStatement(IfStatementSyntax @if)
    {
        // Optimization: If statement is false
        if (@if.Condition.GetInnerExpression().IsKind(SyntaxKind.FalseLiteralExpression))
        {
            foreach (var elseIfClause in @if.ElseIfClauses)
            {
                CompileElseIfClause(elseIfClause);
            }

            if (@if.ElseClause is { } elseClause)
            {
                CompileElseClause(elseClause);
            }
            
            return;
        }
        
        // Optimization: Body is a "break" statement with no "else
        if (@if is { ElseIfClauses.Count: 0, ElseClause: null } && IsOnlyBreakStatement(@if.Body) && AreLocalsCaptured(Loops.Last().LocalOffset))
        {
            var elseJumps = new List<int>();
            
            /* TODO */ // will not do :)
        }
        
        var elseJump = new List<int>();
        elseJump = CompileConditionValue(@if.Condition, null, elseJump, false);
        
        CompileStatementList(@if.Body);
        
        // if it has an else clause
        if (@if.ElseClause is { } elseClauses && elseJump.Count > 0)
        {
            if (AlwaysTerminates(@if.Body))
            {
                var elseLabel = Builder.EmitLabel();
                
                CompileStatementList(@if.ElseClause.ElseBody);
                
                PatchJumps(elseJump, elseLabel);
            }
            else
            {
                var thenLabel = Builder.EmitLabel();
                
                Builder.EmitInstruction(Opcode.JUMP, GetLineInformation(@if.ElseClause.ElseBody), 0, 0);
                
                var elseLabel = Builder.EmitLabel();
                CompileStatementList(@if.ElseClause.ElseBody);
                
                var endLabel = Builder.EmitLabel();
                
                PatchJumps(elseJump, elseLabel);
                PatchJumps(elseJump, endLabel);
            }
        }
        else
        {
            var endLabel = Builder.EmitLabel();
            PatchJumps(elseJump, endLabel);
        }

    }

    private void CompileWhileStatement(WhileStatementSyntax @while)
    {
        // # IF CONDITION IS FALSE
        if (@while.Condition.GetInnerExpression().IsKind(SyntaxKind.FalseLiteralExpression))
            return;

        var whl = @while;

        var oldJumps = LoopJumps.Count;
        var oldLocal = LocalStack.Count;
        
        // loops.push_back({oldLocals, nullptr});
        Loops.Add(new Loop(oldLocal, @while.Condition.GetInnerExpression()));
        
        var loopLabel = Builder.EmitLabel();

        var elseJump = new List<int>();
        elseJump = CompileConditionValue(@while.Condition, null, elseJump, false);
        
        foreach (var statement in whl.Body.Statements)
        {
            CompileStatement(statement);
        }
        
        var contLabel = Builder.EmitLabel();
        var backLabel = Builder.EmitLabel();
        
        //setDebugLine(stat->condition); // TODO gonna add that later
        
        
        Builder.EmitInstruction(Opcode.JUMPBACK, GetLineInformation(@while), 0, 0);
        
        var endLabel = Builder.EmitLabel();
        
        PatchJump(@while, backLabel, loopLabel);
        PatchJumps(elseJump, endLabel);
        
        PatchLoopJumps(@while, oldJumps, contLabel, endLabel);
        
        //LoopJumps.Capacity = oldJumps; // its a list cpp sucks :D:D
        
        Loops.RemoveAt(Loops.Count - 1);
        
    }

    private void CompileRepeatUntilStatement(RepeatUntilStatementSyntax repeat)
    {
        var oldJumps = LoopJumps.Count;
        var oldLocal = LocalStack.Count;
        
        Loops.Add(new Loop(oldLocal, repeat.Condition.GetInnerExpression()));
        
        var loopLabel = Builder.EmitLabel();
        
        var block = repeat.Body;
        var rs = new RegisterScope(this);
        
        foreach (var statement in block.Statements)
        {
            CompileStatement(statement);
        }
        
        var contLabel = Builder.EmitLabel();
        int endLabel;
        
        //setDebugLine(stat->condition); // TODO gonna add that later

        if (repeat.Condition.GetInnerExpression().IsKind(SyntaxKind.TrueLiteralExpression))
        {
            CloseLocals(oldLocal, GetLineInformation(repeat));
            endLabel = Builder.EmitLabel();
        }
        else
        {
            var skipJump = new List<int>();
            skipJump = CompileConditionValue(repeat.Condition, null, skipJump, true);

            
            CloseLocals(oldLocal, GetLineInformation(repeat));
            var backLabel = Builder.EmitLabel();
            
            Builder.EmitInstruction(Opcode.JUMPBACK, GetLineInformation(repeat), 0, 0);

            var skipLabel = Builder.EmitLabel();
            endLabel = Builder.EmitLabel();
            
            PatchJump(repeat, backLabel, loopLabel);
            PatchJumps(skipJump, skipLabel);
            
        }
        
        PopLocals(oldLocal);
        
        PatchLoopJumps(@repeat, oldJumps, endLabel, contLabel);
        
        Loops.RemoveAt(Loops.Count - 1);

    }
    
    private void CompileInlineReturn(ReturnStatementSyntax @return, bool fallthrough)
    {
        // setDebugLine(@return)
        
        var frame = InlineFrames.Last();
        
        CompileExpressionListTemp(@return.Expressions , frame.Target, frame.TargetCount, false);
        
        CloseLocals(frame.LocalOffset, GetLineInformation(@return));

        if (fallthrough) return;
        var jumpLabel = Builder.EmitLabel();
        Builder.EmitInstruction(Opcode.JUMP, GetLineInformation(@return), 0, 0);
            
        InlineFrames.Last().ReturnJumps.Add(jumpLabel);

    }
    
    private void CompileReturnStatement(ReturnStatementSyntax @return)
    {
        var rs = new RegisterScope(this);

        var temp = 0;
        var consecutive = false;
        var multRet = false;
        
        // TODO optimizations ;)

        if (@return.Expressions.Count > 0)
        {
            temp = AllocateRegister(@return.Expressions.Count);
            
            var rExprs = @return.Expressions;
            for (var i = 0; i < rExprs.Count; i++)
            {
                if (i + 1 == rExprs.Count)
                {
                    multRet = CompileExpressionTempMultRet(rExprs[i], temp + i);
                }
                else
                {
                    CompileExpressionTempTop(rExprs[i], temp + i);
                }
            }
        }

        CloseLocals(0, GetLineInformation(@return));
        
        Builder.EmitInstruction(Opcode.RETURN, GetLineInformation(@return), temp, multRet ? 0 : @return.Expressions.Count + 1, 0);
    }

    private void CompileLocalStatement(LocalVariableDeclarationStatementSyntax local)
    {
        // TODO - finish
        
        var vars = AllocateRegister(local.Names.Count);
        // NOT SURE IF THIS IS RIGHT, SOMEONE CHECK IT
        CompileExpressionListTemp(local.EqualsValues.Values, vars, local.EqualsValues.Values.Count, true);
        
        for (var i = 0; i < local.Names.Count; i++)
        {
            PushLocal(local.Names[i], vars + i);
           // Variables.Add(local.Names[i], new Local());
        }
    }
    
    // add TryCompileUnrolledFor for optimizations
    private void CompileNumericForStatement(NumericForStatementSyntax numericForLoop)
    {
        var rs = new RegisterScope(this);
        
        // TODO - optimizations
        
        var oldLocals = LocalStack.Count;
        var oldJumps = LoopJumps.Count;
        
        Loops.Add(new Loop(oldLocals, null ));

        var regs = AllocateRegister(3);
        var varreg = regs + 2;
        
        // giving to acedia
        //if (Variable* il = variables.find(stat->var); il && il->written)
        //  varreg = allocReg(stat, 1);
        
        CompileExpressionTemp(numericForLoop.InitialValue, regs+2);
        CompileExpressionTemp(numericForLoop.FinalValue, regs+0);
        
        if (numericForLoop.StepValue != null)
        {
            CompileExpressionTemp(@numericForLoop.StepValue, regs+1);
        }
        else
        {
            Builder.EmitInstruction(Opcode.LOADN, GetLineInformation(numericForLoop), regs+1, 1, 0);
        }
        
        var forLabel = Builder.EmitLabel();
        Builder.EmitInstruction(Opcode.FORNPREP, GetLineInformation(numericForLoop), regs, 0);
        
        var loopLabel = Builder.EmitLabel();

        if (varreg != regs + 2)
            Builder.EmitInstruction(Opcode.MOVE, GetLineInformation(numericForLoop), varreg, regs + 2, 0);
        
        
        PushLocal(numericForLoop, varreg);

        CompileStatementList(numericForLoop.Body);
        
        CloseLocals(oldLocals, GetLineInformation(numericForLoop));
        PopLocals(oldLocals);
        
        var contLabel = Builder.EmitLabel();
        var backLabel = Builder.EmitLabel();
        
        Builder.EmitInstruction(Opcode.FORNLOOP, GetLineInformation(numericForLoop), regs, 0);
        
        var endLabel = Builder.EmitLabel();
        
        PatchJump(numericForLoop, forLabel, endLabel);
        PatchJump(numericForLoop, backLabel, loopLabel);
        
        PatchLoopJumps(numericForLoop, oldJumps, endLabel, contLabel);
        
        Loops.RemoveAt(Loops.Count - 1);
        
    }

    private void CompileGenericForStatement(GenericForStatementSyntax genericForLoop)
    {
        var rs = new RegisterScope(this);
        
        var oldLocals = LocalStack.Count;
        var oldJumps = LoopJumps.Count;
        
        Loops.Add(new Loop(oldLocals, null ));
        
        var regs = AllocateRegister(3);
        
        CompileExpressionListTemp(genericForLoop.Expressions, regs, 3, true);

        var vars = AllocateRegister(Math.Max(genericForLoop.Body.Statements.Count, 2));
        
        var skipLabel = Builder.EmitLabel();
        Builder.EmitInstruction(Opcode.FORGPREP, GetLineInformation(genericForLoop), regs, 0);
        
        var loopLabel = Builder.EmitLabel();

        for (var i = 0; i < genericForLoop.Body.Statements.Count; i++)
        {
            PushLocal(genericForLoop.Body.Statements[i], vars + i);
        }
        
        CompileStatementList(genericForLoop.Body);
        
        CloseLocals(oldLocals, GetLineInformation(genericForLoop));
        PopLocals(oldLocals);
        
        var contLabel = Builder.EmitLabel();
        var backLabel = Builder.EmitLabel();
        
        Builder.EmitInstruction(Opcode.FORGLOOP, GetLineInformation(genericForLoop), regs, 0);
        Builder.EmitAuxData(0 | genericForLoop.Body.Statements.Count);
        
        var endLabel = Builder.EmitLabel();
        
        PatchJump(genericForLoop, skipLabel, endLabel);
        PatchJump(genericForLoop, backLabel, loopLabel);
        
        PatchLoopJumps(genericForLoop, oldJumps, endLabel, contLabel);
        
        Loops.RemoveAt(Loops.Count - 1);
        
    }
    
    
    private void CompileStatementList(StatementListSyntax statementList)
    {
        
        var rs = new RegisterScope(this);
        var oldLocals = LocalStack.Count;
        foreach (var statement in statementList.Statements)
        {
            CompileStatement(statement);
        }
        
        CloseLocals(oldLocals, GetLineInformation(statementList));
        PopLocals(oldLocals);
    }
    
    private void CompileStatement(StatementSyntax statement)
    {
        switch (statement)
        {
            case LocalFunctionDeclarationStatementSyntax:
            case FunctionDeclarationStatementSyntax:
            {
                // Functions do not need to be compiled again
                break;
            }
            case DoStatementSyntax doStatement:
            {
                var oldLocalCount = LocalStack.Count;

                foreach (var childStatement in doStatement.Body.Statements)
                {
                    CompileStatement(childStatement);
                }
                
                CloseLocals(oldLocalCount, GetLineInformation(doStatement));
                PopLocals(oldLocalCount);
                
                break;
            }
            case IfStatementSyntax ifStatement:
            {
                CompileIfStatement(ifStatement);
                break;
            }
            case WhileStatementSyntax whileStatement:
            {
                CompileWhileStatement(whileStatement);
                break;
            }
            case RepeatUntilStatementSyntax repeatUntilStatement:
            {
                CompileRepeatUntilStatement(repeatUntilStatement);
                break;
            }
            case BreakStatementSyntax breakStatement:
            {
                CloseLocals(Loops[Loops.Count - 1].LocalOffset, GetLineInformation(breakStatement));

                var label = Builder.EmitLabel();
                
                Builder.EmitInstruction(Opcode.JUMP, GetLineInformation(breakStatement),0, 0);
                
                LoopJumps.Add(new LoopJump(LoopJumpType.Break, label));
                break;
            }
            case ContinueStatementSyntax continueStatement:
            {
                // check the Continue statement but who cares
                /*
                 if (loops.back().untilCondition)
                    validateContinueUntil(stat, loops.back().untilCondition);
                 */
                
                CloseLocals(Loops[Loops.Count - 1].LocalOffset, GetLineInformation(continueStatement));
                
                var label = Builder.EmitLabel();
                
                Builder.EmitInstruction(Opcode.JUMP, GetLineInformation(continueStatement),0, 0);
                
                LoopJumps.Add(new LoopJump(LoopJumpType.Continue, label));
                break;
            }
            case ReturnStatementSyntax returnStatement:
            {
                CompileReturnStatement(returnStatement);
                break;
            }
            case ExpressionStatementSyntax expressionStatement:
            {
                if (expressionStatement.Expression is MethodCallExpressionSyntax or FunctionCallExpressionSyntax)
                {
                    CompileCallExpression(expressionStatement.Expression, RegisterTop, 0);
                }
                else
                {
                    using (var scope = new RegisterScope(this))
                    {
                        CompileExpressionAuto(expressionStatement.Expression);
                    }
                }
                break;
            }
            case LocalVariableDeclarationStatementSyntax localDeclarationName:
            {
                CompileLocalStatement(localDeclarationName);
                break;
            }
            case NumericForStatementSyntax numericForLoop:
            {
                CompileNumericForStatement(numericForLoop);
                break;
            }
            case GenericForStatementSyntax genericForLoop:
            {
                CompileGenericForStatement(genericForLoop);
                break;
            }
            case AssignmentStatementSyntax assignmentStatement:
            {
                //CompileAssignmentStatement(assignmentStatement);
                break;
            }
            case CompoundAssignmentStatementSyntax compoundAssignmentStatement:
            {
                //CompileCompoundAssignmentStatement(compoundAssignmentStatement);
                break;
            }

            default:
            {
                throw new Exception($"Unsupported statement: {statement.Kind()}");
            }
        }        
    }
    
    /* Functions */
    private int CompileCompilationUnit(CompilationUnitSyntax compilationBody)
    {
        var index = Builder.CreatePrototype(compilationBody, 0, false, GetStartLine(compilationBody));

        var body = compilationBody.Statements;
        foreach (var statment in body.Statements)
        {
            CompileStatement(statment);
        }
        
        Builder.EmitInstruction(Opcode.RETURN, GetLineInformation(compilationBody), 0, 1);

        Builder.FoldJumps();
        
        PopLocals(0);
        
        // Safely finds a possible debug function name
        if (compilationBody.Parent is IdentifierKeyedTableFieldSyntax identifierKeyedTableField)
        {
            Builder.AddPrototypeDebugName(identifierKeyedTableField.Identifier.Text);
        }
        
        Builder.FinalizePrototype(StackSize, Upvalues.Count);
        
        return index;
    }
    
    private int CompileAnonymousFunction(AnonymousFunctionExpressionSyntax anonymousFunction)
    {
        var parameters = anonymousFunction.Parameters.Parameters;
        
        var parameterCount = parameters.Count;
        var isVararg = false;
        
        if (parameterCount > 0 && parameters.Last() is VarArgParameterSyntax)
        {
            parameterCount -= 1;
            isVararg = true;
        }

        var index = Builder.CreatePrototype(anonymousFunction, parameterCount, isVararg, GetStartLine(anonymousFunction));
            
        if (isVararg)
        {
            Builder.EmitInstruction(Opcode.PREPVARARGS, GetLineInformation(parameters.Last()), parameterCount);
        }
        
        var args = AllocateRegister(parameterCount);
        
        for (var i = 0; i < parameterCount - (isVararg ? 1 : 0); i++)
        {
            var parameter = (NamedParameterSyntax) parameters[i];
            PushLocal(parameter, args + i);
        }

        var body = anonymousFunction.Body.Statements;

        foreach (var statment in body)
        {
            CompileStatement(statment);
        }
        
        Builder.EmitInstruction(Opcode.RETURN, GetLineInformation(anonymousFunction), 0, 1);

        Builder.FoldJumps();
        
        PopLocals(0);
        
        // Safely finds a possible debug function name
        if (anonymousFunction.Parent is IdentifierKeyedTableFieldSyntax identifierKeyedTableField)
        {
            Builder.AddPrototypeDebugName(identifierKeyedTableField.Identifier.Text);
        }
        
        Builder.FinalizePrototype(StackSize, Upvalues.Count);
        
        return index;
    }
    
    private int CompileFunctionDeclaration(FunctionDeclarationStatementSyntax functionDeclaration)
    {
        var parameters = functionDeclaration.Parameters.Parameters;
        
        var parameterCount = parameters.Count;
        var isVararg = false;
        var isMethod = functionDeclaration.Name is MethodFunctionNameSyntax;
        
        if (parameterCount > 0 && parameters.Last() is VarArgParameterSyntax)
        {
            parameterCount -= 1;
            isVararg = true;
        }
        
        // Method calls add `self` as a default parameter
        var index = Builder.CreatePrototype(functionDeclaration, parameterCount + (isMethod ? 1 : 0), isVararg, GetStartLine(functionDeclaration));
        
        if (isVararg)
        {
            Builder.EmitInstruction(Opcode.PREPVARARGS, GetLineInformation(parameters.Last()), parameterCount + (isMethod ? 1 : 0));
        }
        
        // varargs are included in the parameters list
        var args = AllocateRegister(parameterCount + (isMethod ? 1 : 0) - (isVararg ? 1 : 0));

        // Add `self` as a default parameter
        if (isMethod)
            PushLocalSelf(functionDeclaration, args);
        
        for (var i = 0; i < parameterCount - (isVararg ? 1 : 0); i++)
        {
            var parameter = (NamedParameterSyntax) parameters[i];
            PushLocal(parameter, args + i + (isMethod ? 1 : 0));
        }

        var body = functionDeclaration.Body.Statements;

        foreach (var statment in body)
        {
            CompileStatement(statment);
        }
        
        // Final exit instruction, could be optimised out in certain cases
        Builder.EmitInstruction(Opcode.RETURN, GetLineInformation(functionDeclaration), 0, 1);

        Builder.FoldJumps();
        
        PopLocals(0);
        
        Builder.AddPrototypeDebugName(functionDeclaration.Name.Name.Text);
        
        Builder.FinalizePrototype(StackSize, Upvalues.Count);

        return index;
    }

    private int CompileFunction(SyntaxNode node)
    {
        switch (node)
        {
            case AnonymousFunctionExpressionSyntax anonymousFunctionExpression:
            {
                return CompileAnonymousFunction(anonymousFunctionExpression);
            }
            case FunctionDeclarationStatementSyntax functionDeclarationStatement:
            {
                return CompileFunctionDeclaration(functionDeclarationStatement);
            }
            case LocalFunctionDeclarationStatementSyntax localFunctionDeclarationStatement:
            {
                /* TODO */
                return 0;
            }
            default:
            {
                throw new Exception($"Unsupported function kind syntax: {node.Kind()}");
            }
        }
    }
    
    private SoftModule CompileOrFail(SyntaxTree syntaxTree)
    {
        
        var mainFunction = SyntaxFactory.AnonymousFunctionExpression(
            SyntaxFactory.ParameterList(SyntaxFactory.SingletonSeparatedList<ParameterSyntax>(SyntaxFactory.VarArgParameter())), 
            ((CompilationUnitSyntax)syntaxTree.GetRoot()).Statements
        );

        var newSyntaxTree = mainFunction.SyntaxTree;
        
        AddScriptSemantics(newSyntaxTree);
        
        var functionWalker = new FunctionWalker();
        functionWalker.Visit(newSyntaxTree.GetRoot());

        AddFunctions(functionWalker.Functions);
        
        foreach (var function in functionWalker.Functions)
        {
            // skip the main function
            if (function == mainFunction)
                continue;
            CompileFunction(function);
        }
        
        var mainPrototypeIndex = CompileAnonymousFunction(mainFunction);
        
        return Builder.CreateModule(mainPrototypeIndex);
    }
    
    public static SoftModule Compile(SyntaxTree syntaxTree) => new Compiler().CompileOrFail(syntaxTree);
}