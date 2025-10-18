using System;
using System.Diagnostics;
using System.Text.Json;
using SharpInsights.Mvp.Helpers;

namespace SharpInsights.Mvp;

public static class ProfilerProcessor
{
    private static readonly JsonSerializerOptions _jsonSerializerOptionsDefault
        = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, WriteIndented = true };

    public static ProjectModel? SelectProject(ProjectModel[] projects)
    {
        Console.WriteLine("\nDigite o numero do projeto iniciador:");
        for (int i = 0; i < projects.Count(); i++)
            Console.WriteLine("{0}: {1}", i, projects[i].Name);

        var indexStr = Console.ReadLine();
        var index = Int32.TryParse(indexStr, out var temp) ? temp : -1;
        if (index < 0 || index > projects.Length)
        {
            return null;
        }

        Console.WriteLine();
        return projects[index];
    }

    public static bool Build(string solutionPath)
    {
        var info = new ProcessStartInfo();
        info.FileName = "dotnet";
        info.ArgumentList.Add("build");
        info.ArgumentList.Add(solutionPath);

        var process = Process.Start(info) ?? throw new InvalidOperationException("Erro ao executar o build da solução!");
        process.WaitForExit();
        return process.ExitCode == 0;
    }

    public static async Task Execute(ProjectModel model)
    {
        var methods = new List<MethodReference>();
        var consumerId = Guid.NewGuid().ToString();
        var consumer = new NamedPipeConsumer(consumerId);
        consumer.Consume(x =>
        {
            var method = JsonSerializer.Deserialize<MethodReference>(x, _jsonSerializerOptionsDefault);
            if (method is null) Console.WriteLine("Receive text invalid!");
            else
            {
                if(method.Assembly.Contains(model.AssemblyName))
                    methods.Add(method);
            }
        });

        var info = new ProcessStartInfo();
        info.FileName = "dotnet";
        info.ArgumentList.Add(model.OutputFilePath);
        info.EnvironmentVariables.Add("CORECLR_ENABLE_PROFILING", "1");
        info.EnvironmentVariables.Add("CORECLR_PROFILER", "{1A0E4016-6891-4685-A6EA-D21DE5CBEE5C}");
        info.EnvironmentVariables.Add("CORECLR_PROFILER_PATH", @"D:\Source\Repos\Dotnet\SharpInsights\src\SharpInsights.Mvp.Profiler\bin\Release\net9.0\win-x64\publish\SharpInsights.Mvp.Profiler.dll");
        info.EnvironmentVariables.Add("SHARP_INSIGHTS_ASSEMBLY", model.AssemblyName);
        info.EnvironmentVariables.Add("SHARP_INSIGHTS_CONSUMER", consumerId);

        var process = Process.Start(info);
        if (process is null)
            throw new InvalidOperationException("Não foi possivel iniciar o processo com profiler.");

        while (!process.HasExited)
        {
            await Task.Delay(100);
        }

        await File.WriteAllTextAsync("./profiler-result.json", JsonSerializer.Serialize(methods, _jsonSerializerOptionsDefault));
    }
}
