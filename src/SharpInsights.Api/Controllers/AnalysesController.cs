using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using SharpInsights.Analysis.Components;
using SharpInsights.Analysis.Components.CallGraphDiagram;
using SharpInsights.Analysis.Components.ClassDiagram.Models;
using SharpInsights.Analysis.Components.Explorer;
using SharpInsights.Analysis.Components.ValueTracking;
using SharpInsights.Api.Models;
using SharpInsights.Api.Services;

namespace SharpInsights.Api.Controllers
{
    [Route("api/analyses")]
    [ApiController]
    public class AnalysesController : ControllerBase
    {
        private readonly AnalysisProcessor _processor;
        private readonly FileHandler _handler;
        private readonly IMemoryCache _cache;

        public AnalysesController(
            AnalysisProcessor processor, 
            FileHandler handler,
            IMemoryCache cache)
        {
            _processor = processor;
            _handler = handler;
            _cache = cache;
        }

        [HttpPost]
        public async Task<IActionResult> StartAnalyses(LocalSolutionAnalysis analysis) 
        {
            var localFile = await _handler.ImportFile(analysis.Zip ?? throw new InvalidDataException("The file is required"));
            var directory = await _handler.UnZipFile(localFile);
            var soluctionFile = await _handler.FindSolution(directory);
            if (soluctionFile is null)
                return NotFound("Solution not found!");

            var guid = _processor.Analyse(soluctionFile);
            return Accepted(guid);
        }

        [HttpGet("{id:guid}/state")]
        public IActionResult GetAnalysesState(Guid id)
        {
            if (_cache.TryGetValue(id, out AnalysisRequest? request) && request is not null)
                return Ok(request.State);
            else
                return NotFound();
            
        }

        [HttpGet("{id:guid}/explorer")]
        public IActionResult GetExplorer(Guid id)
        {
            if (!_cache.TryGetValue(id, out AnalysisRequest? request) || request is null)
                return NotFound();

            if (request.State != ProcessState.Completed)
                return BadRequest();

            var explorer = _cache.Get($"{id}_{Constants.ComponentExplorerName}");
            return Ok(explorer);
        }

        [HttpGet("{id:guid}/classes/methods/entries/{classId}")]
        public IActionResult GetMethods(Guid id, string classId)
        {
            if (!_cache.TryGetValue(id, out AnalysisRequest? request) || request is null)
                return NotFound();

            if (request.State != ProcessState.Completed)
                return BadRequest();

            var cg = _cache.Get<CallGraph>($"{id}_{Constants.ComponentCallGraphName}");
            if (cg is null)
                return NotFound();

            return Ok(cg.Entries);

        }

        [Produces("text/plain")]
        [HttpGet("{id:guid}/diagram/class")]
        public IActionResult GetDiagram(Guid id)
        {
            if (!_cache.TryGetValue(id, out AnalysisRequest? request) || request is null)
                return NotFound();

            if (request.State != ProcessState.Completed)
                return BadRequest();

            var diagram = _cache.Get<Diagram>($"{id}_{Constants.ComponentClassDiagramName}");
            if(diagram is null)
                return NotFound();

            return Ok(GetDiagram(diagram));
        }

        private string GetDiagram(Diagram diagram) 
        {
            var builder = new ClassDiagramBuilder("Solução");

            foreach (var cls in diagram.Classes)
                builder.AddClass(cls);

            foreach (var rlt in diagram.Relationships)
                builder.AddRelationship(rlt);

            return builder.Build();
        }

        [Produces("text/plain")]
        [HttpGet("{id:guid}/diagram/tracking")]
        public IActionResult GetTracking(Guid id)
        {
            if (!_cache.TryGetValue(id, out AnalysisRequest? request) || request is null)
                return NotFound();

            if (request.State != ProcessState.Completed)
                return BadRequest();

            var tracking = _cache.Get<TrackingResult>($"{id}_{Constants.ComponentValueTrackingName}");
            if (tracking is null)
                return NotFound();

            return Ok(GetTracking(tracking));
        }

        private string GetTracking(TrackingResult tracking) 
        { 
            var builder = new FlowTrackingBuilder();

            foreach (var item in tracking.Relations)
                builder.AddRelation(item);

            return builder.Build();
        }

        [Produces("text/plain")]
        [HttpGet("{id:guid}/diagram/call-graph")]
        public IActionResult GetCallGraph(Guid id)
        {
            if (!_cache.TryGetValue(id, out AnalysisRequest? request) || request is null)
                return NotFound();

            if (request.State != ProcessState.Completed)
                return BadRequest();

            var tracking = _cache.Get<CallGraph>($"{id}_{Constants.ComponentCallGraphName}");
            if (tracking is null)
                return NotFound();

            return Ok(GetCallGraph(tracking));
        }

        private string GetCallGraph(CallGraph cg)
        {
            var builder = new FlowCallGraphBuilder();

            foreach (var node in cg.Nodes)
                builder.AddMethod(node);

            foreach (var edge in cg.Edges)
                builder.AddRelation(edge);

            return builder.Build();
        }

    }
}
