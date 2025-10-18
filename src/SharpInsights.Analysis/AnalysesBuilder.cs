using Microsoft.CodeAnalysis.MSBuild;
using Microsoft.Extensions.Logging;
using SharpInsights.Analysis.Components;
using SharpInsights.Analysis.Components.CallGraphDiagram;
using SharpInsights.Analysis.Components.ClassDiagram;
using SharpInsights.Analysis.Components.Explorer;
using SharpInsights.Analysis.Components.ValueTracking;
using SharpInsights.Analysis.Helpers;

namespace SharpInsights.Analysis
{
    public class AnalysesBuilder
    {
        private readonly List<INodeHandler> _handlers = new List<INodeHandler>();
        private readonly ILogger _logger;

        private AnalysesBuilder(ILogger logger)
        {
            _logger = logger;
        }

        public AnalysesBuilder UseExplorer() 
        {
            _handlers.Add(new ExplorerWalker());    
            return this; 
        }

        public AnalysesBuilder UseClassDiagram()
        {
            _handlers.Add(new ClassDiagramWalker());
            return this;
        }

        public AnalysesBuilder UseCallGraph()
        {
            _handlers.Add(new CallGraphWalker());
            return this;
        }

        public AnalysesBuilder UseValueTracking()
        {
            _handlers.Add(new ValueTrackingWalker());
            return this;
        }

        public async Task<IDictionary<string, object>> BuildAsync(string solutionPath) 
        {
            _logger.LogInformation("start analyses solution");

            using var workspace = MSBuildWorkspace.Create();
            workspace.WorkspaceFailed += (sender, e) => Console.WriteLine($"[MSBuildWorkspace] {e.Diagnostic}");
            var solution = await workspace.OpenSolutionAsync(solutionPath);

            _logger.LogInformation("Open Solution");

            var analysis = new AnalysisHandler(_handlers);
            var data = await analysis.AnalyzeAsync(solution);

            _logger.LogInformation("analysis of the solution completed successfully");

            return data;
        }

        public static AnalysesBuilder Create() 
            => new AnalysesBuilder(new LoggerHelper(new LoggerHelperOptions { Loglevel = LogLevel.Information}));

        public static AnalysesBuilder Create(LoggerHelperOptions options)
            => new AnalysesBuilder(new LoggerHelper(options));

        public static AnalysesBuilder Create(ILogger logger)
            => new AnalysesBuilder(logger);
    }
}
