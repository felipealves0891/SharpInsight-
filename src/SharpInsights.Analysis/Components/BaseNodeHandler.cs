using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components
{
    public abstract class BaseNodeHandler : INodeHandler
    {
        public abstract void RegisterHandle(IAnalysisWalker analysis);
        public abstract (string Key, object Data) GetData(Solution solution);
        public virtual ValueTask StartDocument(Document document, CancellationToken token = default) => ValueTask.CompletedTask;
        public virtual ValueTask StartProject(Project project, CancellationToken token = default) => ValueTask.CompletedTask;
        public virtual ValueTask EndDocument(Document document, CancellationToken token = default) => ValueTask.CompletedTask;
        public virtual ValueTask EndProject(Project project, CancellationToken token = default) => ValueTask.CompletedTask;
    }
}
