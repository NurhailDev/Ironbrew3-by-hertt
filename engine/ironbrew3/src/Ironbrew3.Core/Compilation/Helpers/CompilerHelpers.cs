// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using System.Collections.Immutable;
using Ironbrew3.Core.Compilation.IR;
using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis;
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;

// ReSharper disable ConvertToUsingDeclaration

namespace Ironbrew3.Core.Compilation;

public class Local
{
    public string Name = "none";
    
    public int Register;
    public bool Allocated;
    public bool Captured;
    public int DebugPC;
}

internal class Jump
{
    public int Source;
    public int Target;
}

internal class LoopJump
{
    public LoopJump(LoopJumpType type, int label)
    {
        Type = type;
        Label = label;
    }

    public LoopJumpType Type;
    public int Label;
}

internal class Loop
{
    public Loop(int localOffset, ExpressionSyntax? untilCondition)
    { // added a null, dont forget to check it
        LocalOffset = localOffset;
        UntilCondition = untilCondition;
    }

    public int LocalOffset;
    public ExpressionSyntax? UntilCondition;
}

internal class InlineFrame
{
    public InlineFrame(SyntaxNode function, int localOffset, int target, int targetCount, List<int> returnJumps)
    {
        Function = function;
        LocalOffset = localOffset;
        Target = target;
        TargetCount = targetCount;
        ReturnJumps = returnJumps;
    }

    public SyntaxNode Function;
    public int LocalOffset;
    public int Target;
    public int TargetCount;
    public List<int> ReturnJumps;
}

internal class Capture
{
    public Capture(CaptureType type, int data)
    {
        Type = type;
        Data = data;
    }

    public CaptureType Type;
    public int Data;
}

internal partial class Compiler
{
    private List<Local> LocalStack = new();

    private List<IVariable> Upvalues = new();
    
    private List<LoopJump> LoopJumps = new();
    private List<Loop> Loops = new();
    private List<InlineFrame> InlineFrames = new();
    
    private List<Capture> Captures = new();

    private Builder Builder = new();

    public int RegisterTop = -1;
    private int StackSize = 1;
    
    public List<IVariable> VariablesList = new();
    public Dictionary<IVariable, Local> Variables = new();

    public Local SelfLocal;
    
    public Script Semantics;
    public List<SyntaxNode> Functions;

    private int AllocateRegister(int count = 0)
    {
        var top = RegisterTop;
        
        if (top + count > 255) 
            Console.WriteLine("Exceeded safe register limit");

        RegisterTop += count;
        StackSize = Math.Max(StackSize, RegisterTop);

        return top;
    }

    private void PushLocal(SyntaxNode localNode, int register)
    {
        var variable = Semantics.GetVariable(localNode)!;
        var local = Variables[variable];
        
        local.Register = register;
        local.Allocated = true;
        local.DebugPC = Builder.GetPC();
    }

    private void PushLocalSelf(SyntaxNode functionDeclaration, int register)
    {
        var variable = Semantics.GetScope(functionDeclaration)!.FindVariable("self")!;
        var local = Variables[variable];
        
        local.Register = register;
        local.Allocated = true;
        local.DebugPC = Builder.GetPC();
    }
    
    private int GetLocalRegister(IVariable localNode)
    {
        if (Variables.TryGetValue(localNode, out var local))
        {
            return local.Allocated ? local.Register : -1;
        }

        return -1;
    }

    private int GetUpvalue(IVariable local)
    {
        for (var i = 0; i < Upvalues.Count; i++)
        {
            if (Upvalues[i] == local)
                return i;
        }
        
        var variable = Variables[local];

        if (local.WriteLocations.Any())
            variable.Captured = true;
        
        Upvalues.Add(local);

        return Upvalues.Count - 1;
    }

    private void CloseLocals(int start, (int, int) lineInformation)
    {
        var captured = false;
        var captureRegister = int.MaxValue;

        for (var i = start; i < LocalStack.Count; i++)
        {
            var local = LocalStack[i];

            if (!local.Captured) continue;
            
            captured = true;
            captureRegister = Math.Min(captureRegister, local.Register);
        }
        
        if (captured)
        {
            Builder.EmitInstruction(Opcode.CLOSEUPVALS, lineInformation, captureRegister);
        }
    } 
    
    private bool AreLocalsCaptured(int start)
    {
        for (var i = start; i < LocalStack.Count; i++)
        {
            var local = LocalStack[i];

            if (local.Captured)
            {
                return true;
            }
        }

        return false;
    }

    private void PopLocals(int start)
    {
        foreach (var local in LocalStack)
        {
            local.Allocated = false;
        }

        for (var i = start; i < LocalStack.Count; i++)
        {
            LocalStack.RemoveAt(start);
        }
    }
    
    // Return the constant of the ExpressionSyntax
    private int FindConstant(ExpressionSyntax expression)
    {
        throw new NotImplementedException();
    }
    
    // Compilation

    private void CompileExpressionTemp(ExpressionSyntax expression, int target)
    {
        CompileExpression(expression, target, true);    
    }

    private void CompileExpressionListTemp(SeparatedSyntaxList<ExpressionSyntax> list, int target, int targetCount, bool targetTop)
    {
        if (list.Count == targetCount)
        {
            foreach (var expression in list)
            {
                CompileExpressionTemp(expression, target++);
            }
        } 
        else if (list.Count > targetCount)
        {
            foreach (var expression in list)
            {
                CompileExpressionTemp(expression, target++);
            }
            
            for (var i = targetCount; i < list.Count; ++i)
            {
                CompileExpressionAuto(list[i]);
            }
        }
        else if (list.Count > 0)
        {
            foreach (var expression in list)
            {
                CompileExpressionTemp(expression, target++);
            }
            
            //CompileExprTempN(list[list.Count - 1], target + list.size - 1, targetCount - (list.size - 1), targetTop);
        }
        else
        {
            for (var i = 0; i < targetCount; ++i)
            {
                Builder.EmitInstruction(Opcode.LOADNIL, GetLineInformation(list[i]), target++, 0, 0);
            }
        }
    }
    
    private void CompileExpressionTempN(ExpressionSyntax expression, int target, int targetCount, bool targetTop)
    {
        switch (expression)
        {
            case FunctionCallExpressionSyntax:
            case MethodCallExpressionSyntax:
            {
                CompileCallExpression(expression, target, targetCount, targetTop);
                break;
            }
            
            case VarArgExpressionSyntax expr:
            {
                CompileVarargExpression(expr, target, targetCount, targetTop);
                break;
            }
            default:
            {
                CompileExpressionTemp(expression, target);
                
                for (var i = 1; i < targetCount; ++i)
                {
                    Builder.EmitInstruction(Opcode.LOADNIL, GetLineInformation(expression), target++, 0, 0);
                }
                break;
            }
        }
    }

    private void CompileExpressionTempTop(ExpressionSyntax expression, int target)
    {
        using (var scope = new RegisterScope(this, target + 1))
        {
            CompileExpressionTemp(expression, target);
        }
    }

    private bool CompileExpressionTempMultRet(ExpressionSyntax expression, int target)
    {
        switch (expression)
        {
            case FunctionCallExpressionSyntax:
            case MethodCallExpressionSyntax:
            {
                using (var scope = new RegisterScope(this, target)) 
                {   
                    CompileCallExpression(expression, target, 0, true, true);
                }

                return true;
            }
            case VarArgExpressionSyntax varargExpression:
            {
                using (var scope = new RegisterScope(this, target))
                {
                    CompileVarargExpression(varargExpression, target, 0, true);
                }

                return true;
            }
        }
        
        CompileExpressionTemp(expression, target);
        return false;
    }

    private int CompileExpressionAuto(ExpressionSyntax expression)
    {
        var register = AllocateRegister(1);
        CompileExpressionTemp(expression, register);
        return register;
    }
    
    private void PatchJump(SyntaxNode node, int label, int target)
    {
        if(!Builder.PatchJumpD(label, target))
            throw new Exception($"Invalid jump target for {node}");
    }

    // Syntax
    
    private bool AlwaysTerminates(SyntaxNode node)
    {
        if (node.IsKind(SyntaxKind.StatementList))
        {
            var listNode = (StatementListSyntax)node;
            return listNode.Statements.Count > 0 && AlwaysTerminates(listNode.Statements.Last());
        }

        if (node.IsKind(SyntaxKind.ReturnStatement))
        {
            return true;
        }
        
        if (node.IsKind(SyntaxKind.ContinueStatement))
        {
            return true;
        }
        
        if (node.IsKind(SyntaxKind.IfStatement))
        {
            var ifNode = (IfStatementSyntax)node;
            return ifNode.ElseClause != null && AlwaysTerminates(ifNode.Body) &&
                   AlwaysTerminates(ifNode.ElseClause.ElseBody);
        }
        
        return false;
    }

    private void AddScriptSemantics(SyntaxTree syntaxTree)
    {
        Semantics = new Script(ImmutableArray.Create(syntaxTree));

        var stack = new Stack<IScope>();
        stack.Push(Semantics.RootScope);

        while (stack.Count > 0)
        {
            var currentScope = stack.Pop();
            VariablesList.AddRange(currentScope.DeclaredVariables);

            foreach (var childScope in currentScope.ContainedScopes)
            {
                stack.Push(childScope);
            }
        }

        foreach (var variable in VariablesList)
        {
            Variables.Add(variable, new Local());
        }

        Builder.AddSemantics(Semantics);
    }

    private void AddFunctions(List<SyntaxNode> functions) => Functions = functions;

    private bool IsOnlyBreakStatement(SyntaxNode node) => node is BreakStatementSyntax or StatementListSyntax { Statements: [BreakStatementSyntax] };

    private ContinueStatementSyntax ExtractContinueStatement(StatementListSyntax block)
    {
        throw new NotImplementedException(); // needs to get the continue statement from a block i guess
    }
    private static int GetStartLine(SyntaxNode node) => node.GetLocation().GetLineSpan().StartLinePosition.Line;
    
    private static int GetLastLine(SyntaxNode node) => node.GetLocation().GetLineSpan().EndLinePosition.Line;
    
    private static (int, int) GetLineInformation(SyntaxNode node)
    {
        var lineSpan = node.GetLocation().GetLineSpan();
        return (lineSpan.StartLinePosition.Line, lineSpan.EndLinePosition.Line);
    }
}