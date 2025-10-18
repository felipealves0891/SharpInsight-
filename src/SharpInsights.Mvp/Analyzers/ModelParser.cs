using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis.MSBuild;
using SharpInsights.Mvp.Analyzers;
using SharpInsights.Mvp.Analyzers.Parsers;

namespace SharpInsights.Mvp;

public class ModelParser
{
    public async Task<SolutionModel> SolutionParser(string solutionPath)
    {   
        using var workspace = MSBuildWorkspace.Create();
        workspace.WorkspaceFailed += (sender, e) =>
        {
            Console.WriteLine($"[MSBuildWorkspace] {e.Diagnostic}");
        };

        var solution = await workspace.OpenSolutionAsync(solutionPath);
        return new SolutionModel
        {
            Name = System.IO.Path.GetFileNameWithoutExtension(solutionPath),
            Path = solutionPath,
            Projects = solution.Projects.Select(ProjectParser.Parse)
        };
    }

}
