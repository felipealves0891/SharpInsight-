using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components.ValueTracking
{
    public record SimpleSymbol(string Id, string Name, string Kind, string? Type, string? ContainingNamespace, string? ContainingType, string? ContainingMethod);
    public record Relation(SimpleSymbol Target, List<SimpleSymbol> Symbols, List<object?> Constants) 
    { 
        public string Id { get; init; } = $"@{Guid.NewGuid().ToString("N").Substring(0, 6)}";
    }

    public class TrackingResult
    {
        public HashSet<SimpleSymbol> Symbols { get; } = new();
        public List<Relation> Relations { get; } = new();

        public void Add(Relation r)
        {
            Symbols.Add(r.Target);
            foreach (var s in r.Symbols)
                Symbols.Add(s);

            Relations.Add(r);
        }

        public void Filter(IEnumerable<string> assemblies)
        {
            Symbols.RemoveWhere(x => !assemblies.Contains(x.ContainingNamespace));
            Relations.RemoveAll(x => !assemblies.Contains(x.Target.ContainingNamespace));
        }

    }
}
