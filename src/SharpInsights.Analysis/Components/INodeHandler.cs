using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components
{
    public interface INodeHandler
    {
        void RegisterHandle(IAnalysisWalker analysis);
        ValueTask StartProject(Project project, CancellationToken token = default);
        ValueTask EndProject(Project project, CancellationToken token = default);
        ValueTask StartDocument(Document document, CancellationToken token = default);
        ValueTask EndDocument(Document document, CancellationToken token = default);
        (string Key, object Data) GetData(Solution solution);
    }
}
