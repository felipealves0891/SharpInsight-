using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Diagnostics.Symbols;
using SharpInsights.Analysis.Helpers;

namespace SharpInsights.Analysis.Components.CallGraphDiagram
{
    public class CallGraphWalker : BaseNodeHandler
    {
        private readonly CallGraph _graph;
        private MethodInfo _method;
        private Project? _project;

        public CallGraphWalker()
        {
            _graph = new CallGraph();
            _method = new MethodInfo();
        }

        public override (string Key, object Data) GetData(Solution _)
        {
            _graph.CalculateInputMethods();
            return (Constants.ComponentCallGraphName, _graph);
        }

        public override void RegisterHandle(IAnalysisWalker analysis)
        {
            analysis.HandleBefore(SyntaxKind.MethodDeclaration, 
                (model, node) => ProxyHelper.Call<MethodDeclarationSyntax>(model, node, HandleMethodDeclarationSyntax));
            
            analysis.HandleBefore(SyntaxKind.InvocationExpression,
                (model, node) => ProxyHelper.Call<InvocationExpressionSyntax>(model, node, HandleInvocationExpressionSyntax));
        }

        public override ValueTask StartProject(Project project, CancellationToken token = default)
        {
            _project = project;
            return base.StartProject(project, token);
        }

        public override ValueTask EndProject(Project project, CancellationToken token = default)
        {
            _project = null;
            return base.EndProject(project, token);
        }

        private void HandleMethodDeclarationSyntax(SemanticModel model, MethodDeclarationSyntax syntax)
        {
            var symbol = model.GetDeclaredSymbol(syntax);
            if (symbol is null)
                return;

            var assemblyName = symbol.ContainingAssembly.Name.ToString();
            if (assemblyName != _project?.AssemblyName)
                return;

            _method.Clear();
            _method.Fill(symbol, _project?.Name ?? "");
        }

        private void HandleInvocationExpressionSyntax(SemanticModel model, InvocationExpressionSyntax syntax)
        {
            var info = model.GetSymbolInfo(syntax);
            var calleeSymbol = info.Symbol as IMethodSymbol;

            var assemblyName = calleeSymbol?.ContainingAssembly.Name.ToString();
            if (assemblyName != _project?.AssemblyName)
                return;

            if (calleeSymbol != null)
            {
                _graph?.AddEdge(_method.Clone(), new MethodInfo(calleeSymbol, _project?.Name ?? ""));
            }
            else
            {
                Console.WriteLine(info.Symbol?.ToDisplayString() ?? "Symbol não tem uma representação textual");
            }
        }

    }
}
