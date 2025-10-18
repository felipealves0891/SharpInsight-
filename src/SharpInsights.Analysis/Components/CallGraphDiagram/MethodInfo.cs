using Microsoft.CodeAnalysis;
using Microsoft.Diagnostics.Symbols;
using SharpInsights.Analysis.Components.ClassDiagram.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Components.CallGraphDiagram
{
    public class MethodInfo
    {
        private string _internalId = string.Empty;
        private MethodInfo(string id) => _internalId = id;


        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ReturnType { get; set; } = string.Empty;
        public string Visibility { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public string Namespace { get; set; } = string.Empty;
        public string Project { get; set; } = string.Empty;
        public List<string> Parameters { get; set; } = new List<string>();

        public MethodInfo()
        {}

        public MethodInfo(IMethodSymbol symbol, string projectName = "")
        {
            Fill(symbol, projectName);
        }

        public void Fill(IMethodSymbol symbol, string projectName = "")
        {
            Name = symbol.Name;
            ReturnType = symbol.ReturnType.ToDisplayString();
            Parameters = new List<string>();
            Visibility = symbol.DeclaredAccessibility.ToString().ToLower();
            Class = symbol.ContainingType.Name;
            Namespace = symbol.ContainingNamespace.Name;
            Project = projectName;

            foreach (var item in symbol.Parameters) 
                Parameters.Add(item.ToDisplayString());

            var containing = symbol.ContainingType.ToDisplayString();
            var paramList = string.Join(", ", Parameters);
            Id = CreateId();
        }

        private string CreateId()
        {
            var paramList = string.Join(", ", Parameters);
            _internalId = $"{Project}#{Namespace}#{Class}#{Name}#{ReturnType}#{paramList}";
            return Guid.NewGuid().ToString().Substring(0, 6);
        }

        public MethodInfo Clone() 
        {
            return new MethodInfo (_internalId)
            { 
                Id = Id,
                Name = Name,
                ReturnType = ReturnType,
                Visibility = Visibility,
                Parameters = Parameters.ToList(),
                Class = Class,
                Namespace = Namespace,
                Project = Project
            };
        }

        public void Clear() 
        {
            Id = string.Empty;
            Name = string.Empty;
            ReturnType = string.Empty;
            Visibility = "public";
            Parameters = new List<string>(); 
            Project = string.Empty;
            Class = string.Empty;
            Namespace = string.Empty;
            _internalId = string.Empty;
        }

        public override string ToString()
            => $"{Visibility} {ReturnType} {Project}.{Namespace}.{Class}.{Name}({string.Join(", ", Parameters)})";

        public override bool Equals(object? obj)
        {
            return obj is MethodInfo other
                && _internalId == other._internalId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_internalId);
        }
    }

}
