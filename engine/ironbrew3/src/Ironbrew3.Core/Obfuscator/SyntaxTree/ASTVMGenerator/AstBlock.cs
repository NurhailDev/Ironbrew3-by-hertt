// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR.Statements;
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator;

public class AstBlock
{
    public readonly StatementListSyntax SelectedAST;
    public List<MinAst> IRFormat = [];
    public RootStatement RootMinAST;
    
    
    public AstBlock(StatementListSyntax? selectedAst)
    {
        SelectedAST = selectedAst!;
        RootMinAST = new RootStatement(this, SelectedAST);
        
        // seperate the AST into individual statements
        if (selectedAst == null) throw new Exception("SelectedAST cannot be null");

    }
    
    public void UpdateIR()
    {
        foreach (var ir in IRFormat)
        {
            ir.StatementIR.UpdateIR();
        }
    }

    public void SetupReferences()
    {
        
    }
    
    public MinAst GetNext(MinAst statement)
    {
        if (statement == null) return null;
        var index = IRFormat.FindIndex(x => x == statement);
        if (index == -1 || index + 1 >= IRFormat.Count) return null;
        return IRFormat[index + 1];
    }
    
    public MinAst GetPrevious(MinAst statement)
    {
        if (statement == null) return null;
        var index = IRFormat.FindIndex(x => x == statement);
        if (index <= 0) return null;
        return IRFormat[index - 1];
    }
    
    public MinAst GetParent(MinAst statement)
    {
        if (statement == null) return null;
        var parent = statement.Statement.Parent;
        
        // if parent == statement.Statement return the parent of the parent, parent will not be null
        if (parent != SelectedAST)
        {
            parent = parent!.Parent;
        }
        
        // find the parent in the IRFormat, if it doesn't exist, return SelectedAST, because it is the root of the block
        var parentAst = IRFormat.Find(x => x.SyntaxNode == parent);
        return parentAst == null ? RootMinAST : parentAst!;
    }
}