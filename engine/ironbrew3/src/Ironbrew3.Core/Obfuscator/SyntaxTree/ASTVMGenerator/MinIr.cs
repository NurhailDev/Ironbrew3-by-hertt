// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 

using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator;

public class MinIr
{
    public AstBlock AstBlock;
    public StatementListSyntax Root;
    
    public MinAst Statement;
    public MinAst? NextStatement;
    public MinAst? PreviousStatement;
    
    public MinAst? ParentStatement;
    
    public MinAst? JumpReferenceStatement;
    
    public Dictionary<MinIr, int> Children = new();
    
    
    
    public MinIr(AstBlock root, MinAst statement)
    {
        Statement = statement;
        AstBlock = root;
        Root = AstBlock.SelectedAST!;
    }


    public void UpdateIR()
    {
        foreach (var t in AstBlock.IRFormat)
        {
            // assign the next and previous statements, use IRFormat
            if (t == Statement)
            {
                NextStatement = AstBlock.GetNext(t);
                PreviousStatement = AstBlock.GetPrevious(t);
                ParentStatement = AstBlock.GetParent(t);
            }
        }
    }
    
    public void SetupReferences()
    {
        foreach (var t in AstBlock.IRFormat)
        {
            if (t == Statement)
            {
            }
        }
    }
}