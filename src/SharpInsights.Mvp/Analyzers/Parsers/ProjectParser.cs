using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SharpInsights.Mvp.Analyzers.Parsers;

public static class ProjectParser
{
    public static ProjectModel Parse(Project project)
    {
        var classPerNamespace = new Dictionary<string, List<ClassModel>>();
        foreach (var document in project.Documents)
        {
            var root = document.GetSyntaxRootAsync().GetAwaiter().GetResult();
            if (root is null)
                continue;

            var semanticModel = document.GetSemanticModelAsync().GetAwaiter().GetResult();
            if (semanticModel is null)
                continue;

            var classParser = new ClassParser(semanticModel);
            foreach (var ns in GetNamespaces(root))
            {
                if (classPerNamespace.TryGetValue(ns.Name.ToString(), out var classes))
                {
                    classes.AddRange(classParser.Parse(ns));
                }
                else
                {
                    classPerNamespace[ns.Name.ToString()] = [];
                    classPerNamespace[ns.Name.ToString()].AddRange(classParser.Parse(ns));
                }
            }

        }

        var namespaces = new List<NamespaceModel>();
        foreach (var keyValuePair in classPerNamespace)
        {
            namespaces.Add(new NamespaceModel
            {
                Name = keyValuePair.Key,
                Classes = keyValuePair.Value
            });
        }

        return new ProjectModel
        {
            Name = project.Name,
            AssemblyName = project.AssemblyName,
            OutputFilePath = project.OutputFilePath ?? "",
            References = project.ProjectReferences.Select(x => x.ProjectId.Id).ToList(),
            OutputType = project.CompilationOptions?.OutputKind.ToString(),
            Namespaces = namespaces
        };
    }

    private static List<BaseNamespaceDeclarationSyntax> GetNamespaces(SyntaxNode root)
    {
        var nodes = root.DescendantNodes().ToArray();
        var namespaces = new List<BaseNamespaceDeclarationSyntax>();
        namespaces.AddRange(nodes.OfType<NamespaceDeclarationSyntax>());
        namespaces.AddRange(nodes.OfType<FileScopedNamespaceDeclarationSyntax>());
        return namespaces;
    }
}
