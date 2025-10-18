using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components.CallGraphDiagram
{
    public class CallEdge
    {
        public CallEdge(MethodInfo caller, MethodInfo callee)
        {
            Caller = caller;
            Callee = callee;
        }

        public MethodInfo Caller { get; private set; }
        public MethodInfo Callee { get; private set; }

        public override string ToString()
            => $"{Caller} -> {Callee}";
    }
}
