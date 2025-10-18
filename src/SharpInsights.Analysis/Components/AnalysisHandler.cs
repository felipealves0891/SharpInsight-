using Microsoft.Build.Evaluation;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components
{
    public class AnalysisHandler : AnalysisWalker, IAnalysisWalker
    {
        private readonly IEnumerable<INodeHandler> _handlers;
        
        public AnalysisHandler(IEnumerable<INodeHandler> handlers)
        {
            _handlers = handlers;

            foreach (var handler in handlers)
                handler.RegisterHandle(this);
        }

        public async Task<IDictionary<string, object>> AnalyzeAsync(Solution solution, CancellationToken ct = default)
        {
            foreach (var project in solution.Projects)
            {
                await BroadCast(async (handler, ct) => await handler.StartProject(project, ct), ct);

                foreach (var document in project.Documents)
                {
                    await BroadCast(async (handler, ct) => await handler.StartDocument(document, ct), ct);

                    var root = await document.GetSyntaxRootAsync(ct);
                    if (root is null)
                        continue;

                    SemanticModel = await document.GetSemanticModelAsync(ct);
                    if (SemanticModel is null)
                        continue;

                    Visit(root);

                    await BroadCast(async (handler, ct) => await handler.EndDocument(document, ct), ct);
                }

                await BroadCast(async (handler, ct) => await handler.EndProject(project, ct), ct);
            }

            var results = new Dictionary<string, object>();
            await BroadCast(async (handler, ct) => 
            {
                var (key, data) = handler.GetData(solution);
                results[key] = data;
                await ValueTask.FromResult(results);
            }, ct);

            return results;
        }

        private async Task BroadCast(Func<INodeHandler, CancellationToken, ValueTask> action, CancellationToken ct = default)
        {
            await Parallel.ForEachAsync(_handlers, ct, async (handler, ct) => await action(handler, ct));
        }

        public void HandleNext(SyntaxKind[] kinds, Action<SemanticModel, SyntaxNode> action)
        {
            foreach (var kind in kinds)
                HandleNext(kind, action);
        }

        public void HandleNext(SyntaxKind kind, Action<SemanticModel, SyntaxNode> action)
        {
            if (!NextHandle.ContainsKey(kind))
                NextHandle[kind] = action;
            else
                NextHandle[kind] += action;
        }

        public void HandleBefore(SyntaxKind[] kinds, Action<SemanticModel, SyntaxNode> action)
        {
            foreach (var kind in kinds)
                HandleBefore(kind, action);
        }

        public void HandleBefore(SyntaxKind kind, Action<SemanticModel, SyntaxNode> action)
        {
            if (!BeforeHandle.ContainsKey(kind))
                BeforeHandle[kind] = action;
            else
                BeforeHandle[kind] += action;
        }

        public void Handle(
            SyntaxKind[] kinds,
            Action<SemanticModel, SyntaxNode> action)
        {
            foreach (var kind in kinds)
            {
                HandleBefore(kind, action);
                HandleNext(kind, action);
            }
        }

        public void Handle(
            SyntaxKind kind,
            Action<SemanticModel, SyntaxNode> action)
        {
            HandleBefore(kind, action);
            HandleNext(kind, action);
        }

    }
}
