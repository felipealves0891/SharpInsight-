using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.MSBuild;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SharpInsights.Mvp;

public class CallGraphBuilder
{
    private readonly Dictionary<IMethodSymbol, MethodModel> _methods = new(EqualityComparer<IMethodSymbol>.Default);
    private SemanticModel? _semanticModel;
    private CallGraph? _graph;
    
    public async Task<CallGraph> Build(string solutionPath)
    {
        var workspace = MSBuildWorkspace.Create();
        var solution = await workspace.OpenSolutionAsync(solutionPath);
        _graph = new CallGraph();

        foreach (var project in solution.Projects)
        {
            var compilation = await project.GetCompilationAsync();
            if (compilation == null) continue;

            foreach (var document in project.Documents)
            {
                var syntaxTree = await document.GetSyntaxTreeAsync();
                if (syntaxTree == null) continue;

                _semanticModel = compilation.GetSemanticModel(syntaxTree);
                var root = await syntaxTree.GetRootAsync();

                var build = BuildMethods(root);
                if (build) continue;
                
                if (document.Name.Equals("program.cs", StringComparison.CurrentCultureIgnoreCase))
                    BuildMain(root);    
            }
        }

        return _graph;
    }

    private bool BuildMethods(SyntaxNode root)
    {
        var methods = root.DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .ToArray();

        if (!methods.Any())
            return false;

        foreach (var method in methods)
        {
            var callerSymbol = _semanticModel.GetDeclaredSymbol(method);
            if (callerSymbol == null) continue;

            var invocations = method.DescendantNodes()
                                    .OfType<InvocationExpressionSyntax>();

            foreach (var invocation in invocations)
            {
                var symbolInfo = _semanticModel.GetSymbolInfo(invocation);
                var calleeSymbol = symbolInfo.Symbol as IMethodSymbol;

                if (calleeSymbol != null)
                {
                    _graph?.AddEdge(MethodCreate(callerSymbol), MethodCreate(calleeSymbol));
                }
                else
                {
                    Console.WriteLine(symbolInfo.Symbol?.ToDisplayString() ?? "Symbol não tem uma representação textual");
                }
            }
        }

        return true;
    }

    private void BuildMain(SyntaxNode root)
    {
        var symbol = _semanticModel?.GetSymbolInfo(root);
        var ns = symbol.HasValue ? symbol.Value.Symbol?.ContainingNamespace?.Name : "";

        var model = new MethodModel
        {
            Name = "Main",
            ReturnType = "void",
            Class = "Program",
            Namespace = ns ?? "",
        };
        
        var invocations = root.DescendantNodes()
                                .OfType<InvocationExpressionSyntax>();

        foreach (var invocation in invocations)
        {
            var symbolInfo = _semanticModel.GetSymbolInfo(invocation);
            var calleeSymbol = symbolInfo.Symbol as IMethodSymbol;

            if (calleeSymbol != null)
            {
                _graph?.AddEdge(model, MethodCreate(calleeSymbol));
            }
            else
            {
                Console.WriteLine(symbolInfo.Symbol?.ToDisplayString() ?? "Symbol não tem uma representação textual");
            }
        }
    }

    private MethodModel MethodCreate(IMethodSymbol method)
    {
        if (_methods.TryGetValue(method, out var temp))
            return temp;

        var model = new MethodModel
        {
            Name = method.Name,
            ReturnType = method.ReturnType.Name,
            Class = method.ContainingType.Name,
            Namespace = method.ContainingNamespace.Name,
        };

        _methods[method] = model;
        return model;
    }
}
