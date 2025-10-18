using SharpInsights.Analysis.Components.CallGraphDiagram;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components.CallGraphDiagram
{
    public class CallGraph
    {
        private readonly Dictionary<MethodInfo, HashSet<MethodInfo>> _callers = new();

        private readonly HashSet<CallEdge> _edges = new();
        private readonly HashSet<MethodInfo> _nodes = new();
        private readonly HashSet<MethodInfo> _entries = new();

        public IEnumerable<MethodInfo> Nodes => _nodes;
        public IEnumerable<CallEdge> Edges => _edges;
        public IEnumerable<MethodInfo> Entries => _entries;

        public void AddEdge(MethodInfo caller, MethodInfo callee)
        {
            if (caller == null || callee == null) return;
            _nodes.Add(caller);
            _nodes.Add(callee);
            _edges.Add(new CallEdge(caller, callee));

            if (_callers.TryGetValue(caller, out var callers))
                callers.Add(callee);
            else
                _callers[caller] = [callee];
        }

        public void CalculateInputMethods()
        {
            foreach (var key in _callers.Keys)
            {
                var isCalled = _callers[key].Count() == 0;
                foreach (var value in _callers.Values)
                    isCalled = isCalled || value.Contains(key);

                if (!isCalled) _entries.Add(key);
            }
        }
    }
}
