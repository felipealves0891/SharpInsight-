using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components.ClassDiagram.Models
{
    public enum RelationshipType { Association, Aggregation, Composition, Inheritance, Dependency }

    public class Relationship
    {
        public string Origen { get; }
        public string Target { get; }
        public RelationshipType Type { get; }
        public string MultiplicityOrigen { get; } 
        public string MultiplicityTarget { get; }

        public Relationship(
            string origin,
            string target, 
            RelationshipType type, 
            string multiplicityOrigen, 
            string multiplicityTarget)
        {
            Origen = origin;
            Target = target;
            Type = type;
            MultiplicityOrigen = multiplicityOrigen;
            MultiplicityTarget = multiplicityTarget;
        }
    }
}
