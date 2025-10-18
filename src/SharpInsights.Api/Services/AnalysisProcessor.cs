using Microsoft.Extensions.Caching.Memory;
using SharpInsights.Analysis;
using SharpInsights.Analysis.Components;
using System.Collections.Concurrent;

namespace SharpInsights.Api.Services
{
    public enum ProcessState { None, Awaiting, Processing, Completed }

    public record AnalysisRequest 
    {
        public AnalysisRequest(string solutionPath)
        {
            SolutionPath = solutionPath;
            Id = Guid.NewGuid();
            State = ProcessState.Awaiting;
            ReceiveTime = DateTimeOffset.UtcNow;
        }

        public Guid Id { get; set; }
        public string SolutionPath { get; set; }
        public ProcessState State { get; set; }
        public DateTimeOffset ReceiveTime { get; set; }
        public DateTimeOffset? StartTime { get; set; }
        public DateTimeOffset? EndTime { get; set; }
    }

    public sealed class AnalysisProcessor : IDisposable
    {
        private readonly ConcurrentDictionary<Guid, AnalysisRequest> _requestsById;
        private readonly ConcurrentDictionary<string, AnalysisRequest> _requestsByPath;
        private readonly ConcurrentQueue<Guid> _analysisRequests;
        
        private readonly CancellationTokenSource _cancellationTokenSource;
        private readonly Thread _processor;
        private readonly IMemoryCache _cache;
        private readonly ILogger<AnalysisProcessor> _logger;

        public AnalysisProcessor(
            IMemoryCache cache, 
            ILogger<AnalysisProcessor> logger)
        {
            _analysisRequests = new ConcurrentQueue<Guid>();
            _requestsById = new ConcurrentDictionary<Guid, AnalysisRequest>();
            _requestsByPath = new ConcurrentDictionary<string, AnalysisRequest>();
            _cancellationTokenSource = new CancellationTokenSource();

            _processor = new Thread(RequestsProcessor);
            _processor.Start(_cancellationTokenSource.Token);
            _cache = cache;
            _logger = logger;
        }

        public Guid Analyse(string path) 
        {
            if(_requestsByPath.TryGetValue(path, out var awaitingRequest))
                return awaitingRequest.Id;

            var request = new AnalysisRequest(path);
            _requestsById[request.Id] = request;
            _requestsByPath[request.SolutionPath] = request;
            _analysisRequests.Enqueue(request.Id);
            _cache.Set(request.Id, request);
            return request.Id;
        }

        public void Dispose()
        {
            _cancellationTokenSource.Cancel();
            _processor.Join();
        }

        private void RequestsProcessor(object? threadState)
            => RequestsProcessorAsync(threadState).Wait();

        private async Task RequestsProcessorAsync(object? threadState) 
        { 
            var stoppingToken = threadState is not null 
                              ? (CancellationToken)threadState 
                              : _cancellationTokenSource.Token;

            while (!stoppingToken.IsCancellationRequested) 
            { 
                if(_analysisRequests.TryDequeue(out var id)
                    && _requestsById.TryGetValue(id, out var request)) 
                {
                    _logger.LogInformation("Start request {0}!", id);
                    await RequestProcessAsync(id, request);
                    ClearRequest(id);
                    _logger.LogInformation("End request {0}!", id);
                }
            }
        }

        private async Task RequestProcessAsync(Guid id, AnalysisRequest request) 
        {
            request.State = ProcessState.Processing;
            request.StartTime = DateTimeOffset.UtcNow;
            _cache.Set(id, request);

            var data = await AnalysesBuilder.Create(_logger)
                                      .UseExplorer()
                                      .UseValueTracking()
                                      .UseClassDiagram()
                                      .UseCallGraph()
                                      .BuildAsync(request.SolutionPath);

            request.State = ProcessState.Completed;
            request.EndTime = DateTimeOffset.UtcNow;

            _cache.Set(id, request);
            _cache.Set($"{id}_{Constants.ComponentExplorerName}", data[Constants.ComponentExplorerName]);
            _cache.Set($"{id}_{Constants.ComponentCallGraphName}", data[Constants.ComponentCallGraphName]);
            _cache.Set($"{id}_{Constants.ComponentValueTrackingName}", data[Constants.ComponentValueTrackingName]);
            _cache.Set($"{id}_{Constants.ComponentClassDiagramName}", data[Constants.ComponentClassDiagramName]);
        }

        private void ClearRequest(Guid guid)
        {
            var removed = _requestsById.TryRemove(guid, out var request);
            if (!removed || request is null) return;

            _requestsByPath.TryRemove(request.SolutionPath, out var _);
        }

    }
}
