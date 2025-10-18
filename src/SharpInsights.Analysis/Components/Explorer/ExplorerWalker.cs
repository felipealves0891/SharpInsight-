using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SharpInsights.Analysis.Helpers;

namespace SharpInsights.Analysis.Components.Explorer
{
    public class ExplorerWalker : BaseNodeHandler
    {
        private readonly Dictionary<string, List<string>> _namespacePerProject;
        private readonly Dictionary<string, List<Node>> _classPerNamespace;

        private Project? _currentProject;        

        public ExplorerWalker()
        {
            _namespacePerProject = new Dictionary<string, List<string>>();
            _classPerNamespace = new Dictionary<string, List<Node>>();
        }

        public override async ValueTask StartProject(Project project, CancellationToken token = default)
        {
            _currentProject = project;
            _namespacePerProject[_currentProject.Name] = new List<string>();
            await ValueTask.CompletedTask;
        }

        public override async ValueTask EndProject(Project project, CancellationToken token = default)
        {
            _currentProject = null;
            await ValueTask.CompletedTask;
        }

        public override void RegisterHandle(IAnalysisWalker analysis)
        {
            analysis.HandleBefore(SyntaxKind.NamespaceDeclaration, (model, node) => ProxyHelper.Call<BaseNamespaceDeclarationSyntax>(model, node, NamespaceDeclaration));
            analysis.HandleBefore(SyntaxKind.FileScopedNamespaceDeclaration, (model, node)=> ProxyHelper.Call<BaseNamespaceDeclarationSyntax>(model, node, NamespaceDeclaration));
            analysis.HandleBefore(SyntaxKind.ClassDeclaration, (model, node) => SetNode(model, (ClassDeclarationSyntax)node, "Class"));
            analysis.HandleBefore(SyntaxKind.InterfaceDeclaration, (model, node) => SetNode(model, (InterfaceDeclarationSyntax)node, "Interface"));
            analysis.HandleBefore(SyntaxKind.StructDeclaration, (model, node) => SetNode(model, (StructDeclarationSyntax)node, "Struct"));
            analysis.HandleBefore(SyntaxKind.EnumDeclaration, (model, node) => SetNode(model, (EnumDeclarationSyntax)node, "Enum"));
            analysis.HandleBefore(SyntaxKind.RecordDeclaration, (model, node) => SetNode(model, (EnumDeclarationSyntax)node, "Record"));
        }

        private void NamespaceDeclaration(
            SemanticModel semanticModel, 
            BaseNamespaceDeclarationSyntax node)
        {
            var namespaceName = node.Name.ToString();
            if (_currentProject is null || !_namespacePerProject.TryGetValue(_currentProject.Name, out var namespaces))
                throw new InvalidOperationException($"Project not found to namespace {namespaceName}");

            if(!namespaces.Contains(namespaceName))
                namespaces.Add(namespaceName);

            if (!_classPerNamespace.ContainsKey(namespaceName))
                _classPerNamespace[namespaceName] = new List<Node>();

        }

        private void SetNode(
            SemanticModel semanticModel, 
            BaseTypeDeclarationSyntax syntax, 
            string type) 
        {
            var symbol = semanticModel.GetDeclaredSymbol(syntax);
            if (symbol == null)
                return;

            var @namespace = symbol.ContainingNamespace.ToString() ?? "";
            if (!_classPerNamespace.ContainsKey(@namespace))
                _classPerNamespace[@namespace] = new List<Node>();

            var node = new Node
            {
                Id = symbol.ToDisplayString(),
                Name = symbol.Name,
                FullName = symbol.ToDisplayString(),
                Type = type
            };

            _classPerNamespace[@namespace].Add(node);
        }

        public override (string Key, object Data) GetData(Solution solution)
        {
            var projectNodes = _namespacePerProject.Select(kvp => new Node
            {
                Id = kvp.Key,
                Name = kvp.Key,
                FullName = kvp.Key,
                Type = "Project",
                Children = kvp.Value.Select(namespaceName => new Node
                {
                    Id = namespaceName,
                    FullName = namespaceName,
                    Name = namespaceName,
                    Type = "Namespace",
                    Children = _classPerNamespace[namespaceName]
                }).ToList()
            });

            var solutionName = Path.GetFileNameWithoutExtension(solution.FilePath) ?? "Root";
            return (Constants.ComponentExplorerName, new Node
            {
                Id = solutionName,
                Name = solutionName,
                FullName = solutionName,
                Type = "Project",
                Children = projectNodes.ToList()
            });
        }
    }
}
