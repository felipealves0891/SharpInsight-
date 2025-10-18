using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components.ClassDiagram.Models
{
    public class ClassEqualityComparer : IEqualityComparer<Class>
    {
        public bool Equals(Class? x, Class? y)
        {
            return x is not null
                && y is not null
                && x.Equals(y);
        }

        public int GetHashCode([DisallowNull] Class obj)
        {
            return obj.Name.GetHashCode();
        }
    }
}
