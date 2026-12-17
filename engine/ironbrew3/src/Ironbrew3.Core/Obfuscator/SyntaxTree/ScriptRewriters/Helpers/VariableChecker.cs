// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
using Loretta.CodeAnalysis.Lua;
using Loretta.CodeAnalysis.Lua.Syntax;

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.ScriptRewriters.Helpers;

public class VariableChecker : LuaSyntaxWalker
{
    public List<(IdentifierNameSyntax, LiteralExpressionSyntax, int)> variables = [];
    
    public List<LocalVariableDeclarationStatementSyntax> LocalVariableDeclarations = [];
    
    public List<AssignmentStatementSyntax> AssignmentStatements = [];

    public override void VisitStatementList(StatementListSyntax node)
    {
        if (node.Statements.Count <= 1) return;
        
        // find all local variable declarations in the statement list and collect their names with duplicates removed and add them to variables
        foreach (var statement in node.Statements)
        {
            switch (statement)
            {
                case LocalVariableDeclarationStatementSyntax localVarDecl:
                    VisitLocalVariableDeclarationStatement(localVarDecl);
                    break;
                case AssignmentStatementSyntax assignment:
                    VisitAssignmentStatement(assignment);
                    break;
            }
        }
    }

    public override void VisitLocalVariableDeclarationStatement(LocalVariableDeclarationStatementSyntax node)
    {
        for (var i = 0; i < node.Names.Count; i++)
        {
            var name = node.Names[i];
            if (node.EqualsValues == null || node.EqualsValues.Values.Count <= i) continue;
            
            var value = node.EqualsValues.Values[i];
            if (value is not LiteralExpressionSyntax literal) continue;
                
            var existing = variables.FirstOrDefault(v => v.Item1.Name == name.IdentifierName.Name);
            if (existing != default)
            {
                //variables.RemoveAll(v => v.Item1.Name == name.Name);
                variables.Add((name.IdentifierName, literal, name.SpanStart));
                LocalVariableDeclarations.Add(node);
            }
            else
            {
                variables.Add((name.IdentifierName, literal, name.SpanStart));
                LocalVariableDeclarations.Add(node);
            }

        }

        base.VisitLocalVariableDeclarationStatement(node);
    }


    public override void VisitAssignmentStatement(AssignmentStatementSyntax node)
    {
        for (var i = 0; i < node.Variables.Count; i++)
        {
            var left = node.Variables[i];
            if (left is not IdentifierNameSyntax identifier) continue;
            
            if (node.EqualsValues.Values.Count <= i) continue;
            
            var value = node.EqualsValues.Values[i];
            if (value is not LiteralExpressionSyntax literal) continue;
            
            var existing = variables.FirstOrDefault(v => v.Item1.Name == identifier.Name);
            // get the last occurrence of the identifier in the variables list
            if (existing != default)
            {
                //variables.RemoveAll(v => v.Item1.Name == identifier.Name);
                variables.Add((identifier, literal, identifier.SpanStart));
                AssignmentStatements.Add(node);
            }
            else
            {
                variables.Add((identifier, literal, identifier.SpanStart));
                AssignmentStatements.Add(node);
            }

        }

        base.VisitAssignmentStatement(node);
    }
    
    
}