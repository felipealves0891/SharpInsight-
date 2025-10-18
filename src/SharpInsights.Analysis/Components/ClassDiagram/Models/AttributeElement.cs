using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components.ClassDiagram.Models
{
    public class AttributeElement : Element
    {
        public string Type { get; set; }
        public string[] GenericType { get; set; } = [];
        public bool IsCollection { get; set; } = false;

        public AttributeElement(string name, string type, bool isCollection, Visibility visibility)
            : base(name, visibility)
        {
            Type = type;
            IsCollection = isCollection;
        }

        public AttributeElement(string name, string type, bool isCollection, string[] genericType, Visibility visibility)
            : base(name, visibility)
        {
            Type = type;
            GenericType = genericType;
            IsCollection = isCollection;
        }

        public AttributeElement Clone()
        {
            return new AttributeElement(Name, Type, IsCollection, GenericType, Visibility);
        }

        public override string ToString()
        {
            if (GenericType != null && GenericType.Length > 0)
            {
                var genericTypes = string.Join(", ", GenericType);
                return $"{Visibility.ToString()} {Type}<{genericTypes}> {Name}";
            }

            return $"{Visibility.ToString()} {Type} {Name}";
        }

        public string ToParameterString()
        {
            if (GenericType != null && GenericType.Length > 0)
            {
                var genericTypes = string.Join(", ", GenericType);
                return $"{Type}<{genericTypes}> {Name}";
            }

            return $"{Type} {Name}";
        }

    }
}
