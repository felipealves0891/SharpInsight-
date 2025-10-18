using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SharpInsights.Mvp.Analyzers;

public static class SymbolExtensions
{
    public static SimpleSymbol ToSimple(this ISymbol symbol)
    {
        var kind = symbol.Kind.ToString(); // Local, Parameter, Field...
        var type = (symbol as ILocalSymbol)?.Type.Name
                ?? (symbol as IParameterSymbol)?.Type.Name
                ?? (symbol as IFieldSymbol)?.Type.Name
                ?? (symbol as IPropertySymbol)?.Type.Name
                ?? null;

        var containingType = symbol.ContainingType?.Name;
        var containingMethod = symbol.ContainingSymbol is IMethodSymbol m ? m.Name : null;

        return new SimpleSymbol(
            symbol.Name,
            kind,
            type,
            containingType,
            containingMethod);
    }
}
    
public class ValueTracker : CSharpSyntaxWalker
{
    private readonly SemanticModel _semanticModel;
    public TrackingResult Result { get; } = new();

    public ValueTracker(SemanticModel semanticModel)
    {
        _semanticModel = semanticModel;
    }

    public override void VisitAssignmentExpression(AssignmentExpressionSyntax node)
    {
        var left = _semanticModel.GetSymbolInfo(node.Left).Symbol;
        if (left != null)
        {
            List<ISymbol> rights = node.Right
                .DescendantNodesAndSelf()
                .OfType<IdentifierNameSyntax>()
                .Select(id => _semanticModel.GetSymbolInfo(id).Symbol)
                .Where(s => s != null)
                .ToList()!;

            Result.Add(new Relation(left.ToSimple(), rights.Select(x => x.ToSimple()).ToList(), new List<object?>()));
        }
        
        base.VisitAssignmentExpression(node);
    }

    public override void VisitInvocationExpression(InvocationExpressionSyntax node)
    {
        var methodSymbol = _semanticModel.GetSymbolInfo(node.Expression).Symbol as IMethodSymbol;
        if (methodSymbol == null || methodSymbol.Parameters.Length == 0)
            return;

        var args = node.ArgumentList.Arguments;
        for (int i = 0; i < methodSymbol.Parameters.Length; i++)
        {
            var param = methodSymbol.Parameters[i];
            var symbols = new List<ISymbol>();
            var constants = new List<object?>();

            if (i < args.Count)
            {
                var argExpr = args[i].Expression;
                symbols.AddRange(
                    argExpr.DescendantNodesAndSelf()
                           .OfType<IdentifierNameSyntax>()
                           .Select(id => _semanticModel.GetSymbolInfo(id).Symbol)
                           .Where(s => s != null)!);
            }
            else if (param.HasExplicitDefaultValue)
            {
                constants.Add(param.ExplicitDefaultValue);
            }

            if (symbols.Count > 0 || constants.Count > 0)
                Result.Add(new Relation(param.ToSimple(), symbols.Select(x => x.ToSimple()).ToList(), constants));
        }
        
        base.VisitInvocationExpression(node);
    }

}
