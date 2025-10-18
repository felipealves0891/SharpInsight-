using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components.ClassDiagram.Models
{
    public enum Visibility { Public, Private, Protected, Internal }

    public abstract class Element
    {
        public string Name { get; set; }
        public Visibility Visibility { get; set; }

        public Element(string name, Visibility visibility)
        {
            Name = name;
            Visibility = visibility;
        }

    }
}
