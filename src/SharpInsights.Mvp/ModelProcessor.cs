using System;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;

namespace SharpInsights.Mvp;

public static class ModelProcessor
{
    public static async Task<(SolutionModel Solution, CallGraph Graph)> Process(string solutionPath)
    {
        var sw = Stopwatch.StartNew();

        if (!MSBuildLocator.IsRegistered)
            MSBuildLocator.RegisterDefaults();

        var builder = new CallGraphBuilder();
        var callGraph = await builder.Build(solutionPath);

        var graphTime = sw.ElapsedMilliseconds;
        sw.Reset();
        sw.Start();

        var parser = new ModelParser();
        var models = await parser.SolutionParser(solutionPath);

        var parserTime = sw.ElapsedMilliseconds;
        sw.Reset();
        sw.Start();

        using var fileStream = File.Create("content.json");
        var output = new { Model = models, CallGraph = callGraph };

        JsonSerializer.Serialize(fileStream, output, new JsonSerializerOptions
        {
            PropertyNamingPolicy = new LowerCaseNamingPolicy(),
            WriteIndented = true
        });

        var serializeTime = sw.ElapsedMilliseconds;
        sw.Stop();

        Console.WriteLine("Graph: {0}", graphTime);
        Console.WriteLine("Parser: {0}", parserTime);
        Console.WriteLine("Serialize: {0}", serializeTime);

        return (output.Model, output.CallGraph);
    }

    private class LowerCaseNamingPolicy : JsonNamingPolicy
    {
        public override string ConvertName(string name)
            => name.ToLowerInvariant();
    }

}
