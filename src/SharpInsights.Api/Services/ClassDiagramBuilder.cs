using SharpInsights.Analysis.Components.ClassDiagram.Models;
using System;
using System.Text;
using System.Xml.Linq;

namespace SharpInsights.Api.Services
{
    public class ClassDiagramBuilder
    {
        private readonly StringBuilder _builder;
        private readonly Dictionary<string, StringBuilder> _namespace;
        private readonly StringBuilder _relationsBuilder;

        public ClassDiagramBuilder(string title) 
        {
            _builder = new StringBuilder();
            _namespace = new Dictionary<string, StringBuilder>();
            _relationsBuilder = new StringBuilder();

            _builder.Append("---");
            _builder.AppendLine();
            _builder.Append("title: ");
            _builder.Append(title);
            _builder.AppendLine();
            _builder.Append("---");
            _builder.AppendLine();
            _builder.Append("classDiagram");
            _builder.AppendLine();
        }

        public ClassDiagramBuilder AddClass(Class cls)
        {
            var ns = cls.Namespace ?? "Root";
            if (!_namespace.ContainsKey(ns)) _namespace[ns] = new StringBuilder();
            var builder = _namespace[ns];
            var indentation = "  ";

            builder.Append(indentation);
            builder.Append("class ");
            builder.Append(cls.Name);
            builder.Append(" {");
            AddAnnotations(builder, indentation, cls.Type);
            AddProperties(builder, indentation, cls.Attributes);
            AddMethods(builder, indentation, cls.Methods);
            builder.Append(indentation);
            builder.Append("}");
            builder.AppendLine();
            return this;
        }

        private void AddAnnotations(StringBuilder builder, string indentation, string type) 
        {
            if (string.IsNullOrEmpty(type))
                return;

            builder.AppendLine();
            builder.Append(" ");
            builder.Append(indentation);
            builder.Append(type);
            builder.AppendLine();
        }

        private void AddProperties(StringBuilder builder, string indentation, IEnumerable<AttributeElement> attributes) 
        {
            foreach (var attribute in attributes)
            {
                builder.AppendLine();
                builder.Append(" ");
                builder.Append(indentation);
                builder.Append(VisibilityText(attribute.Visibility));
                builder.Append(attribute.Type.Replace("<", "~").Replace(">", "~"));
                builder.Append(" ");
                builder.Append(indentation);
                builder.Append(attribute.Name);
            }

            builder.AppendLine();
        }

        private void AddMethods(StringBuilder builder, string indentation, IEnumerable<MethodElement> methods)
        {
            foreach (var method in methods)
            {
                builder.AppendLine(); 
                builder.Append(" ");
                builder.Append(indentation);
                builder.Append(VisibilityText(method.Visibility));
                builder.Append(method.Name);
                builder.Append("(");
                builder.AppendJoin(",", method.Parameters.Select(x => x.Name));
                builder.Append(")");
                builder.Append(" ");
                builder.Append(indentation);
                builder.Append(method.ReturnType.Replace("<", "~").Replace(">", "~"));
            }

            builder.AppendLine();
        }

        private string VisibilityText(Visibility visibility) => visibility switch
        {
            Visibility.Public => "+",
            Visibility.Private => "-",
            Visibility.Protected => "#",
            _ => "~",
        };

        public ClassDiagramBuilder AddRelationship(Relationship relationship)
        {
            _relationsBuilder.AppendLine();
            _relationsBuilder.Append("  ");
            _relationsBuilder.Append(relationship.Origen);
            _relationsBuilder.Append(" ");
            _relationsBuilder.Append(RelationshipTypeText(relationship.Type));
            _relationsBuilder.Append(" ");
            _relationsBuilder.Append(relationship.Target);
            _relationsBuilder.AppendLine();
            return this;
        }

        private string RelationshipTypeText(RelationshipType type) => type switch
        {
            RelationshipType.Inheritance => "<|--",
            RelationshipType.Composition => "*--",
            RelationshipType.Aggregation => "o--",
            RelationshipType.Association => "-->",
            RelationshipType.Dependency => "..>",
            _ => "--"
        };

        public string Build()
        {
            foreach (var (key, builder) in _namespace)
            {
                _builder.Append("namespace ");
                _builder.Append(key);
                _builder.Append(" {");
                _builder.AppendLine();
                _builder.Append(builder);
                _builder.AppendLine();
                _builder.Append("}");
                _builder.AppendLine();
            }

            _builder.Append(_relationsBuilder);

            return _builder.ToString();
        }
    }
}
