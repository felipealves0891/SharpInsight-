using SharpInsights.Analysis.Components.CallGraphDiagram;
using System.Text;

namespace SharpInsights.Api.Services
{
    public class FlowCallGraphBuilder
    {
        private readonly Dictionary<string, HashSet<string>> _projects;
        private readonly Dictionary<string, HashSet<string>> _namespaces;
        private readonly Dictionary<string, HashSet<MethodInfo>> _classes;
        private readonly List<CallEdge> _relations;

        public FlowCallGraphBuilder()
        {
            _projects = new Dictionary<string, HashSet<string>>();
            _namespaces = new Dictionary<string, HashSet<string>>();
            _classes = new Dictionary<string, HashSet<MethodInfo>>();
            _relations = new List<CallEdge>();
        }

        public FlowCallGraphBuilder AddMethod(MethodInfo methodInfo)
        {
            if (!_projects.ContainsKey(methodInfo.Project)) _projects[methodInfo.Project] = new HashSet<string>();
            _projects[methodInfo.Project].Add(methodInfo.Namespace);

            if (!_namespaces.ContainsKey(methodInfo.Namespace)) _namespaces[methodInfo.Namespace] = new HashSet<string>();
            _namespaces[methodInfo.Namespace].Add(methodInfo.Class);

            if (!_classes.ContainsKey(methodInfo.Class)) _classes[methodInfo.Class] = new HashSet<MethodInfo>();
            _classes[methodInfo.Class].Add(methodInfo);

            return this; 
        }

        public FlowCallGraphBuilder AddRelation(CallEdge edge)
        {
            AddMethod(edge.Caller);
            AddMethod(edge.Callee);
            _relations.Add(edge);
            return this;
        }

        public string Build()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("flowchart LR");

            foreach (var name in _projects.Keys)
            {
                builder.AppendFormat("  subgraph {0}[{1}]\n", CreateId(), name);
                BuildProject(builder, name);
                builder.AppendFormat("  end\n");
            }

            foreach (var relation in _relations)
                builder.AppendFormat("  {0}-->{1}\n", relation.Caller.Id, relation.Callee.Id);

            return builder.ToString();
        }

        private void BuildProject(StringBuilder builder, string projectName)
        {
            foreach (var ns in _projects[projectName])
            {
                builder.AppendFormat("    subgraph {0}[{1}]\n", CreateId(), ns);
                BuildNamespace(builder, ns);
                builder.AppendFormat("    end\n");
            }

        }

        private void BuildNamespace(StringBuilder builder, string ns)
        {
            foreach (var cls in _namespaces[ns])
            {
                builder.AppendFormat("      subgraph {0}[{1}]\n", CreateId(), cls);
                BuildClass(builder, cls);
                builder.AppendFormat("      end\n");
            }
        }

        private void BuildClass(StringBuilder builder, string className)
        {
            foreach (var info in _classes[className])
                builder.AppendFormat("        {0}[\"{1}\"]\n", info.Id, info.Name);
        }

        private string CreateId()
            => Guid.NewGuid().ToString().Substring(0, 6);

    }
}
