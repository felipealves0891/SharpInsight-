using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components
{
    public interface IAnalysisWalker
    {
        Task<IDictionary<string, object>> AnalyzeAsync(Solution solution, CancellationToken cancellationToken = default);

        void HandleBefore(SyntaxKind kind,
            Action<SemanticModel, SyntaxNode> action);

        void HandleBefore(SyntaxKind[] kind,
            Action<SemanticModel, SyntaxNode> action);

        void HandleNext(SyntaxKind kind,
            Action<SemanticModel, SyntaxNode> action);

        void HandleNext(SyntaxKind[] kind,
            Action<SemanticModel, SyntaxNode> action);

        void Handle(SyntaxKind kind,
            Action<SemanticModel, SyntaxNode> action);

        void Handle(SyntaxKind[] kind,
            Action<SemanticModel, SyntaxNode> action);

    }
}
