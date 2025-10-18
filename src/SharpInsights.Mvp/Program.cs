
using SharpInsights.Mvp;

var solutionPath = @"D:\Source\Repos\Dotnet\MyQueue\MyQueue.sln";

ProfilerProcessor.Build(solutionPath);
var output = await ModelProcessor.Process(solutionPath);
var project = ProfilerProcessor.SelectProject(output.Solution.Projects.ToArray()) ?? throw new InvalidOperationException("Projeto invalido!");
await ProfilerProcessor.Execute(project);