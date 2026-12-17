using Ironbrew3.Core.Obfuscator.IR;
using Loretta.CodeAnalysis.Lua;

namespace Ironbrew3.Core.Compilation;

public class ConstantFolding
{
    /// <summary>
    /// Checks if constant la == ra.
    /// </summary>
    /// <param name="la"></param>
    /// <param name="ra"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    static bool ConstantsEqual(Constant la, Constant ra)
    {
        switch (la.Type)
        {
            case "Nil":
                return ra.Type == "Nil";
            case "Boolean":
                return ra.Type == "Boolean" && la.Value == ra.Value;
            case "Number":
                return ra.Type == "Number" && la.Value == ra.Value;
            case "String":
                return ra.Type == "String" && la.Value == ra.Value;
            
            default:
                throw new Exception("Unexpected constant type in comparison");
        }
    }

    /// <summary>
    /// Folds unary expression.
    /// </summary>
    /// <param name="result"></param>
    /// <param name="op"></param>
    /// <param name="arg"></param>
    /// <exception cref="Exception"></exception>
    static void FoldUnary(ref Constant result, SyntaxKind op, Constant arg)
    {
        // Doesn't Loretta automatically do these?
        // Ill add it either way..
        // todo : Fix. Loretta is so fucking overly "complex(retarded)" that doing a simple task of checking what kind of operator an expression has is fucking retarded fuck Loretta honestly.
        switch (op)
        {
            case SyntaxKind.NotKeyword:
                if (arg.Type != "Unknown")
                {
                    result = arg.IsTruthful() ? new LuaTrue() : new LuaFalse();
                }
                break;
            case SyntaxKind.MinusToken:
                if (arg.Type == "Number")
                {
                    result = new LuaDouble(-((LuaDouble)arg).Value);
                }
                break;
            case SyntaxKind.LengthExpression: // Why isn't it named LengthToken ? Fucking incosistent and weird ass names for your shitty compiler @GGG-Killer
                // Should also fix for StringRefs but I don't really know..
                if (arg.Type == "String")
                {
                    result = new LuaDouble(arg.Value.Length);
                }
                break;
            default:
                throw new Exception("Unexpected unary operation");
        }
    }
    
    /// <summary>
    /// Folds binary expression.
    /// </summary>
    /// <param name="result"></param>
    /// <param name="op"></param>
    /// <param name="la"></param>
    /// <param name="ra"></param>
    /// <exception cref="NotImplementedException"></exception>
    static void FoldBinary(ref Constant result, SyntaxKind op, Constant la, Constant ra)
    {
        // todo : Fix
        var bruh = "?";
        switch (bruh)
        {
            case "+":
                if (la.Type == "Number" && ra.Type == "Number")
                {
                    result = new LuaDouble(((LuaDouble)la).Value + ((LuaDouble)ra).Value);
                }
                break;
            
            case "-":
                if (la.Type == "Number" && ra.Type == "Number")
                {
                    result = new LuaDouble(((LuaDouble)la).Value - ((LuaDouble)ra).Value);
                }
                break;
            
            case "*":
                if (la.Type == "Number" && ra.Type == "Number")
                {
                    result = new LuaDouble(((LuaDouble)la).Value * ((LuaDouble)ra).Value);
                }
                break;
            
            case "/":
                if (la.Type == "Number" && ra.Type == "Number")
                {
                    result = new LuaDouble(((LuaDouble)la).Value / ((LuaDouble)ra).Value);
                }
                break;
            
            case "%":
                if (la.Type == "Number" && ra.Type == "Number")
                {
                    var laValue = ((LuaDouble)la).Value;
                    var raValue = ((LuaDouble)ra).Value;
                    
                    result = new LuaDouble(laValue - double.Floor(laValue / raValue) * raValue);
                }
                break;
            
            case "^" or "**": // Pow.
                if (la.Type == "Number" && ra.Type == "Number")
                {
                    result = new LuaDouble(double.Pow(((LuaDouble)la).Value, ((LuaDouble)ra).Value));
                }
                break;
                
            case "..":
                break;
            
            case "~=":
                if (la.Type != "Unknown" && ra.Type != "Unknown")
                {
                    if (!ConstantsEqual(la, ra))
                        result = new LuaTrue();
                    else
                        result = new LuaFalse();
                }
                break;
            
            case "==":
                if (la.Type != "Unknown" && ra.Type != "Unknown")
                {
                    if (ConstantsEqual(la, ra))
                        result = new LuaTrue();
                    else
                        result = new LuaFalse();
                }
                break;
            
            case "<":
                if (la.Type == "Number" && ra.Type == "Number")
                {
                    if (((LuaDouble)la).Value < ((LuaDouble)ra).Value)
                        result = new LuaTrue();
                    else
                        result = new LuaFalse();
                }
                break;
            
            case "<=":
                if (la.Type == "Number" && ra.Type == "Number")
                {
                    if (((LuaDouble)la).Value <= ((LuaDouble)ra).Value)
                        result = new LuaTrue();
                    else
                        result = new LuaFalse();
                }
                break;

            case ">":
                if (la.Type == "Number" && ra.Type == "Number")
                {
                    if (((LuaDouble)la).Value > ((LuaDouble)ra).Value)
                        result = new LuaTrue();
                    else
                        result = new LuaFalse();
                }
                break;
            
            case ">=":
                if (la.Type == "Number" && ra.Type == "Number")
                {
                    if (((LuaDouble)la).Value >= ((LuaDouble)ra).Value)
                        result = new LuaTrue();
                    else
                        result = new LuaFalse();
                }
                break;
            
            case "and":
                break;
            case "or":
                break;
            
            default:
                throw new Exception("Unexpected binary operation");
        }
    }

    void FoldConstants()
    {
        throw new NotImplementedException();
    }
}