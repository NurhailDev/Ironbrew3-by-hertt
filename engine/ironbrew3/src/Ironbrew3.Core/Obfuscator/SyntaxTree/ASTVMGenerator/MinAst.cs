// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 

using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Helpers;
using Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.IR;
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator;

public class MinAst
{
    public AstBlock Root;
    public LuaSyntaxNode SyntaxNode;
    public StatementSyntax Statement;
    public StatementOpcode StatementOpcode;
    public MinIr StatementIR;
    // create a static index that increments every time a new MinAST is created, this is used to give each MinAST a unique identifier
    private static int _indexCounter = 0;
    public int Index;
    
    public MinAst(AstBlock root, StatementSyntax seperatedAst, bool incementIndex = true)
    {
        Root = root;
        Statement = seperatedAst;
        StatementIR = new MinIr(root, this);
        SyntaxNode = seperatedAst;

        StatementOpcode = StatementToOpcode.StatementOpcodeMapping[Statement.Kind()];
        if (incementIndex)
            Index = _indexCounter++;
    }
    
    public MinAst(AstBlock root, LuaSyntaxNode seperatedAst, bool incementIndex = true)
    {
        Root = root;
        if (seperatedAst.Parent is not CompilationUnitSyntax)
            Statement = (StatementSyntax)seperatedAst.Parent!;
        StatementIR = new MinIr(root, this);
        SyntaxNode = seperatedAst;

        StatementOpcode = StatementToOpcode.StatementOpcodeMapping[seperatedAst.Kind()];
        if (incementIndex)
            Index = _indexCounter++;
    }

    public void SetupReferences()
    {
        // if the statement should jump to another statement, add reference

        if (!JumpHelpers.CanStatementJump(this))
            return;

        if (StatementOpcode is StatementOpcode.IfStatement)
        {
            StatementIR.JumpReferenceStatement = Root.IRFormat[JumpHelpers.FindIfJumpTarget(this)-1];
        }
        else if (StatementOpcode is StatementOpcode.ElseIfStatement)
        {
            StatementIR.JumpReferenceStatement = Root.IRFormat[JumpHelpers.FindElseIfJumpTarget(this)-1];
        }
    }

    public override string ToString()
    {
        return StatementOpcode.ToString();
    }
}