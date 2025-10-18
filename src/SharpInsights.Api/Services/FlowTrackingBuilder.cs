using Microsoft.Diagnostics.Symbols;
using SharpInsights.Analysis.Components.ValueTracking;
using System.Text;

namespace SharpInsights.Api.Services
{
    public class FlowTrackingBuilder
    {
        private readonly StringBuilder _builder;
        private readonly Dictionary<string, HashSet<string>> _namespaces;
        private readonly Dictionary<string, HashSet<string>> _classes;
        private readonly Dictionary<string, HashSet<SimpleSymbol>> _methods;
        private readonly List<Relation> _relations;

        public FlowTrackingBuilder() 
        {
            _builder = new StringBuilder();
            _builder.AppendLine("flowchart LR");
            _namespaces = new Dictionary<string, HashSet<string>>();
            _classes = new Dictionary<string, HashSet<string>>();
            _methods = new Dictionary<string, HashSet<SimpleSymbol>>();
            _relations = new List<Relation>();
        }

        public FlowTrackingBuilder AddRelation(Relation relation) 
        {
            if (string.IsNullOrEmpty(relation.Target.ContainingNamespace) 
                || relation.Target.ContainingNamespace.StartsWith("System", StringComparison.CurrentCultureIgnoreCase)
                || relation.Target.ContainingNamespace.StartsWith("Microsoft", StringComparison.CurrentCultureIgnoreCase))
                return this;


            _relations.Add(relation);
            AddSymbol(relation.Target);
            foreach (var symbol in relation.Symbols) AddSymbol(symbol);
            return this;
        }

        private void AddSymbol(SimpleSymbol symbol)
        {
            var nsp = !string.IsNullOrEmpty(symbol.ContainingNamespace) ? symbol.ContainingNamespace : "global_namespace";
            var cls = !string.IsNullOrEmpty(symbol.ContainingType) ? symbol.ContainingType : "global_class";
            var mtd = !string.IsNullOrEmpty(symbol.ContainingMethod) ? symbol.ContainingMethod : "global_method";

            if (!_namespaces.ContainsKey(nsp)) _namespaces[nsp] = new HashSet<string>();
            _namespaces[nsp].Add(cls);

            if (!_classes.ContainsKey(cls)) _classes[cls] = new HashSet<string>();
            _classes[cls].Add(mtd);

            if (!_methods.ContainsKey(mtd)) _methods[mtd] = new HashSet<SimpleSymbol>();
            if(!_methods[mtd].Any(x => x.Name == symbol.Name))
                _methods[mtd].Add(symbol);
        }

        public string Build() 
        {
            NamespaceRender();
            RelationRender();
            return _builder.ToString(); 
        }

        private void NamespaceRender() 
        {
            foreach (var (name, classes) in _namespaces)
            {
                _builder.AppendFormat("  subgraph {0}\n", name);

                foreach (var cls in classes)
                {
                    _builder.AppendFormat("    subgraph {0}\n", cls);
                    ClassRender(cls);
                    _builder.Append("    end\n");
                }

                _builder.Append("  end\n");
            }
        }

        private void ClassRender(string cls)
        {
            var methods = _classes[cls];
            foreach (var (name, symbols) in _methods)
            {
                _builder.AppendFormat("      subgraph {0}\n", name);
                foreach (var symbol in symbols) MethodRender(symbol);
                _builder.Append("      end\n");

            }
        }

        private void MethodRender(SimpleSymbol symbol) 
        {
            _builder.AppendFormat("        {0}[\"{1}\"]\n", symbol.Id, string.IsNullOrEmpty(symbol.Name) ? symbol.Id : symbol.Name);
        }

        private void RelationRender()
        {
            foreach (var relation in _relations)
            {
                foreach (var symbol in relation.Symbols)
                {
                    _builder.AppendFormat("  {0}-->{1}\n", relation.Target.Id, symbol.Id);
                }
            }
        }

    }
}
