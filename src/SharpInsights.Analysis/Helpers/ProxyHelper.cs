using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Helpers
{
    public static class ProxyHelper
    {
        public static void Call<TSyntax>(
            SemanticModel semanticModel,
            SyntaxNode node,
            Action<SemanticModel, TSyntax> action)
            where TSyntax : SyntaxNode
        {
            action(semanticModel, (TSyntax)node);
        }
    }
}
