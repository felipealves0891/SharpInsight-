using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components.ClassDiagram.Models
{
    public class MethodElement : Element
    {
        public string ReturnType { get; set; }
        public List<AttributeElement> Parameters { get; set; } = new List<AttributeElement>();

        public MethodElement(string name, string returnType, Visibility visibility)
            : base(name, visibility)
        {
            ReturnType = returnType;
        }

        public MethodElement Clone()
        {
            return new MethodElement(Name, ReturnType, Visibility)
            {
                Parameters = this.Parameters.Select(p => p.Clone()).ToList()
            };
        }

        public override string ToString()
        {
            var paramsString = string.Join(", ", Parameters.Select(p => p.ToParameterString()));
            return $"{Visibility.ToString()} {ReturnType} {Name}({paramsString})";
        }

    }
}
