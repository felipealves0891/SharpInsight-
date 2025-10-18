using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharpInsights.Analysis.Helpers;

namespace SharpInsights.Analysis.Components.ClassDiagram.Models
{
    public class Class : IEquatable<Class>
    {
        public string Name { get; set; } = string.Empty;
        public string? Namespace { get; set; }
        public string? Project { get; set; }
        public List<AttributeElement> Attributes { get; set; } = new List<AttributeElement>();
        public List<MethodElement> Methods { get; set; } = new List<MethodElement>();
        public List<string> Interfaces { get; set; } = new List<string>();
        public string? Base { get; set; }
        public string Type { get; set; } = string.Empty;

        public Class Clone()
        {
            return new Class
            {
                Name = this.Name.DiagramNormalize(),
                Attributes = this.Attributes.Select(a => a.Clone()).ToList(),
                Methods = this.Methods.Select(m => m.Clone()).ToList(),
                Interfaces = this.Interfaces.Select(i => i.DiagramNormalize()).ToList(),
                Base = this.Base?.DiagramNormalize(),
                Type = this.Type.DiagramNormalize(),
                Namespace = this.Namespace?.DiagramNormalize(),
                Project = this.Project?.DiagramNormalize()
            };
        }

        public void Clear()
        {
            Name = string.Empty;
            Attributes.Clear();
            Methods.Clear();
            Interfaces.Clear();
            Base = null;
            Type = string.Empty;
            Namespace = null;
            Project = null;
        }

        public bool Equals(Class? other)
        {
            return other is not null 
                && Name == other.Name;
        }

        public override string ToString()
        {
            return Name;
        }

    }
}
