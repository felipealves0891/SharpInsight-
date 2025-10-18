using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SharpInsights.Analysis.Components.Explorer;
using SharpInsights.Analysis.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SharpInsights.Analysis.Components.ValueTracking
{
    public class ValueTrackingWalker : BaseNodeHandler
    {
        private readonly TrackingResult _result;

        public ValueTrackingWalker()
        {
            _result = new TrackingResult();
        }

        public override (string Key, object Data) GetData(Solution solution)
        {
            var assemblies = solution.Projects.Select(x => x.AssemblyName);
            _result.Filter(assemblies);
            return (Constants.ComponentValueTrackingName, _result);
        }

        public override void RegisterHandle(IAnalysisWalker analysis)
        {
            analysis.HandleBefore(SyntaxKind.AddAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.AndAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.CoalesceAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.DivideAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.ExclusiveOrAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.LeftShiftAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.ModuloAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.MultiplyAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.OrAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.RightShiftAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.SimpleAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.SubtractAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.UnsignedRightShiftAssignmentExpression,
                (model, node) => ProxyHelper.Call<AssignmentExpressionSyntax>(model, node, HandleAssignmentExpressionSyntax));

            analysis.HandleBefore(SyntaxKind.InvocationExpression,
                (model, node) => ProxyHelper.Call<InvocationExpressionSyntax>(model, node, HandleInvocationExpressionSyntax));
        }

        private void HandleInvocationExpressionSyntax(SemanticModel model, InvocationExpressionSyntax node)
        {
            // A maneira mais segura de obter o IMethodSymbol é usando GetSymbolInfo
            // na própria InvocationExpressionSyntax (o 'node' inteiro).
            var symbolInfo = model.GetSymbolInfo(node);
            var methodSymbol = symbolInfo.Symbol as IMethodSymbol;

            // Se o símbolo não for o método, às vezes pode estar no CandidateSymbols
            // em casos de sobrecarga não resolvida (embora GetSymbolInfo(node) seja
            // geralmente confiável para invocações resolvidas).
            if (methodSymbol == null)
            {
                // Se GetSymbolInfo(node) não resolveu, tentamos o seu método original
                // para MemberAccessExpressionSyntax, embora GetSymbolInfo(node) seja o padrão.
                // O Roslyn já faz essa resolução internamente.
                var exprSymbolInfo = model.GetSymbolInfo(node.Expression);
                methodSymbol = exprSymbolInfo.Symbol as IMethodSymbol;
            }

            if (methodSymbol == null || methodSymbol.Parameters.Length == 0)
                return;

            // ... o restante do seu código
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
                               .Select(id => model.GetSymbolInfo(id).Symbol)
                               .Where(s => s != null)!);

                    // Adicionalmente, você pode tentar obter o valor constante direto
                    // do argumento se for o caso.
                    var constantValue = model.GetConstantValue(argExpr);
                    if (constantValue.HasValue)
                    {
                        constants.Add(constantValue.Value);
                    }
                }
                else if (param.HasExplicitDefaultValue)
                {
                    constants.Add(param.ExplicitDefaultValue);
                }

                if (symbols.Count > 0 || constants.Count > 0)
                    _result.Add(new Relation(param.ToSimple(), symbols.Select(x => x.ToSimple()).ToList(), constants));
            }
        }

        private void HandleAssignmentExpressionSyntax(SemanticModel model, AssignmentExpressionSyntax node)
        {
            var left = model.GetSymbolInfo(node.Left).Symbol;
            if (left != null)
            {
                List<ISymbol> rights = node.Right
                    .DescendantNodesAndSelf()
                    .OfType<IdentifierNameSyntax>()
                    .Select(id => model.GetSymbolInfo(id).Symbol)
                    .Where(s => s != null)
                    .ToList()!;

                _result.Add(new Relation(left.ToSimple(), rights.Select(x => x.ToSimple()).ToList(), new List<object?>()));
            }
        }
    }
}
