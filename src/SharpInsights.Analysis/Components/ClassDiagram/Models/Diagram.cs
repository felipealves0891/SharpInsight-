using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components.ClassDiagram.Models
{
    public class Diagram
    {
        public string Title { get; set; }
        public List<Class> Classes { get; set; } = new();
        public List<Relationship> Relationships { get; set; } = new();

        public Diagram(string title, Dictionary<string, Class> classes)
        {
            Title = title;
            Classes = classes.Values.Distinct(new ClassEqualityComparer()).ToList();
            RelationshipInheritanceFinder(classes); // Generalização (Herança)
            RelationshipDependencyFinder(classes); // Dependência
            RelationshipAssociationFinder(classes); // Associação
            RelationshipCompositionFinder(classes); // Composição
        }

        private void RelationshipCompositionFinder(Dictionary<string, Class> classes)
        {
            foreach (var cls in Classes)
            {
                foreach (var attribute in cls.Attributes)
                {
                    if (classes.TryGetValue(attribute.Type, out var @class))
                    {
                        var isDependent = false;
                        foreach (var method in cls.Methods)
                        {
                            var dependencies = new List<Class>();
                            foreach (var parameter in method.Parameters)
                                if(parameter.Type == attribute.Type)
                                    isDependent = true;
                        }

                        if (isDependent) continue;
                        Relationships.Add(new Relationship(
                            cls.Name,
                            @class.Name,
                            RelationshipType.Composition,
                            "1",
                            "1"));
                    }
                }
            }
        }

        private void RelationshipInheritanceFinder(Dictionary<string, Class> classes) 
        {
            foreach (var cls in Classes)
            {
                if (!string.IsNullOrEmpty(cls.Base) && classes.TryGetValue(cls.Base, out var baseClass)) 
                { 
                    Relationships.Add(new Relationship(
                        cls.Name,
                        baseClass.Name,
                        RelationshipType.Inheritance,
                        "1",
                        "1"));
                }
            }
        }

        private void RelationshipDependencyFinder(Dictionary<string, Class> classes)
        {
            foreach (var cls in Classes)
            {
                foreach (var method in cls.Methods)
                {
                    var dependencies = new List<Class>();
                    foreach (var parameter in method.Parameters)
                    {
                        if(classes.TryGetValue(parameter.Type, out var type))
                        {
                            Relationships.Add(new Relationship(
                            cls.Name,
                            type.Name,
                            RelationshipType.Dependency,
                            "1",
                            "1"));
                        }
                    }
                }
            }
        }

        private void RelationshipAssociationFinder(Dictionary<string, Class> classes)
        {
            foreach (var cls in Classes)
            {
                foreach (var attribute in cls.Attributes)
                {
                    if (attribute.IsCollection)
                        continue;

                    foreach (var type in attribute.GenericType)
                    {
                        if(classes.TryGetValue(type, out var @class)) 
                        { 
                            Relationships.Add(new Relationship(
                                cls.Name,
                                @class.Name,
                                RelationshipType.Association,
                                "1",
                                "*"));
                        }
                    }
                }
            }
        }

    }
}
