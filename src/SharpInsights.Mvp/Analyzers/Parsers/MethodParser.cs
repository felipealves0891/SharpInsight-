using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SharpInsights.Mvp.Analyzers.Parsers;

public class MethodParser
{
    private readonly SemanticModel _semanticModel;

    public MethodParser(SemanticModel? semanticModel)
    {
        ArgumentNullException.ThrowIfNull(semanticModel, nameof(semanticModel));
        _semanticModel = semanticModel;
    }

    public IEnumerable<MethodModel> Parse(IEnumerable<MethodDeclarationSyntax> methods)
    {
        foreach (var method in methods)
        {
            var methodModel = new MethodModel
            {
                Name = method.Identifier.Text,
                ReturnType = method.ReturnType.ToString(),
                IsAsync = method.Modifiers.Any(SyntaxKind.AsyncKeyword),
                IsVirtual = method.Modifiers.Any(SyntaxKind.VirtualKeyword),
                IsStatic = method.Modifiers.Any(SyntaxKind.StaticKeyword),
                IsOverride = method.Modifiers.Any(SyntaxKind.OverrideKeyword),
                GenericTypes = method.TypeParameterList?.Parameters
                    .Select(p => p.Identifier.Text).ToList() ?? new List<string>(),
                Parameters = method.ParameterList.Parameters
                    .Select(p => new ParameterModel
                    {
                        Name = p.Identifier.Text,
                        Type = p.Type?.ToString() ?? "unknown",
                        IsRef = p.Modifiers.Any(SyntaxKind.RefKeyword),
                        IsOut = p.Modifiers.Any(SyntaxKind.OutKeyword),
                        DefaultValue = p.Default?.Value?.ToString()
                    }).ToList()
            };

            // Chamadas dentro do método
            var invocations = method.DescendantNodes().OfType<InvocationExpressionSyntax>();
            methodModel.Calls = MethodCallsParser(invocations);

            // Variáveis locais
            var locals = method.DescendantNodes().OfType<LocalDeclarationStatementSyntax>();
            methodModel.LocalVariables = LocalVariablesParser(locals);
            yield return methodModel;
        }
    }

    private IEnumerable<MethodCall> MethodCallsParser(IEnumerable<InvocationExpressionSyntax> invocations)
    {
        foreach (var call in invocations)
        {
            var symbolInfo = _semanticModel.GetSymbolInfo(call);
            if (symbolInfo.Symbol is IMethodSymbol calledMethod)
            {
                var parameters = calledMethod.Parameters
                    .Select(p => new ParameterModel
                    {
                        Name = p.Name,
                        Type = p.Type?.ToString() ?? "unknown",
                    }).ToList();

                yield return new MethodCall
                {
                    TargetNamespace = calledMethod.ContainingNamespace.ToString() ?? string.Empty,
                    TargetClass = calledMethod.ContainingType.Name,
                    TargetMethod = calledMethod.Name,
                    Arguments = parameters ?? new()
                };
            }
        }
    }
    
    private IEnumerable<LocalVariableModel> LocalVariablesParser(IEnumerable<LocalDeclarationStatementSyntax> locals)
    {
        foreach (var local in locals)
        {
            foreach (var variable in local.Declaration.Variables)
            {
                yield return new LocalVariableModel
                {
                    Name = variable.Identifier.Text,
                    Type = local.Declaration.Type.ToString()
                };
            }
        }
    }
}
