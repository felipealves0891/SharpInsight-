using System;
using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SharpInsights.Mvp;

public abstract class Model
{
    [JsonIgnore]
    public Guid Id { get; } = Guid.NewGuid();
    [JsonIgnore]
    public string ModelType { get; private set; }
    
    protected Model(string type)
    {
        ModelType = type;
    }
}

public class SolutionModel : Model
{
    public SolutionModel() : base(nameof(SolutionModel))
    {
    }

    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public IEnumerable<ProjectModel> Projects { get; set; } = [];
}

public class ProjectModel : Model
{
    public ProjectModel() : base(nameof(ProjectModel))
    {
    }

    public string Name { get; set; } = string.Empty;
    public List<NamespaceModel> Namespaces { get; set; } = new();
    public List<Guid> References { get; set; } = new();
    public string AssemblyName { get; set; } = string.Empty;
    public string OutputFilePath { get; set; } = string.Empty;
    public string? OutputType { get; set; } = string.Empty;
}

public class NamespaceModel : Model
{
    public NamespaceModel() : base(nameof(NamespaceModel))
    {
    }

    public string Name { get; set; } = string.Empty;
    public IEnumerable<ClassModel> Classes { get; set; } = [];
}


public class InterfaceModel : Model
{
    public InterfaceModel() : base(nameof(InterfaceModel))
    {
    }
    
    public string Name { get; set; } = string.Empty;
    public string Namespace { get; set; } = string.Empty;
    public List<string> GenericTypes { get; set; } = new(); 
    public List<string> BaseClasses { get; set; } = new();
    public IEnumerable<MethodModel> Methods { get; set; } = [];
    public IEnumerable<PropertyModel> Properties { get; set; } = [];
    public IEnumerable<EventModel> Events { get; set; } = [];
}


public class ClassModel : Model
{
    public ClassModel() : base(nameof(ClassModel))
    {
    }

    public string Name { get; set; } = string.Empty;
    public string Namespace { get; set; } = string.Empty;
    public bool IsAbstract { get; set; }
    public bool IsStatic { get; set; }
    public bool IsSealed { get; set; }
    public bool IsPartial { get; set; }
    public List<string> GenericTypes { get; set; } = new();
    public List<string> BaseClasses { get; set; } = new();
    public List<string> Interfaces { get; set; } = new();
    public IEnumerable<MethodModel> Methods { get; set; } = [];
    public IEnumerable<PropertyModel> Properties { get; set; } = [];
    public IEnumerable<EventModel> Events { get; set; } = [];
    public TrackingResult Tracking { get; set; } = new();
}

public class PropertyModel : Model
{
    public PropertyModel() : base(nameof(PropertyModel))
    {
    }
 
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsStatic { get; set; }
    public bool IsVirtual { get; set; }
    public bool IsAbstract { get; set; }
    public bool IsOverride { get; set; }
}

public class EventModel : Model
{
    public EventModel() : base(nameof(EventModel))
    {
    }
 
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}

public class MethodModel : ClosureModel
{
    public MethodModel() : base(nameof(MethodModel))
    {
    }

    public bool IsAsync { get; set; }
    public bool IsVirtual { get; set; }
    public bool IsStatic { get; set; }
    public bool IsOverride { get; set; }
    public List<string> GenericTypes { get; set; } = new();
    public List<ClosureModel> Closures { get; set; } = new();
    public string Class { get; set; } = string.Empty;
    public string Namespace { get; set; } = string.Empty;

    public override string ToString()
    {
        var ns = Namespace + (string.IsNullOrEmpty(Namespace) ? "" : ".");
        return $"{ns}{Class}.{Name}";
    }
}

public class ParameterModel : Model
{
    public ParameterModel() : base(nameof(ParameterModel))
    {
    }
 
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? DefaultValue { get; set; }
    public bool IsRef { get; set; }
    public bool IsOut { get; set; }
}

public class LocalVariableModel : Model
{
    public LocalVariableModel() : base(nameof(LocalVariableModel))
    {
    }

    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}

public class MethodCall : Model
{
    public MethodCall() : base(nameof(MethodCall))
    {
    }

    public string TargetNamespace { get; set; } = string.Empty;
    public string TargetClass { get; set; } = string.Empty;
    public string TargetMethod { get; set; } = string.Empty;
    public List<ParameterModel> Arguments { get; set; } = new();
}

public class ClosureModel : Model
{
    public ClosureModel() : base(nameof(ClosureModel))
    {
    }

    public ClosureModel(string modelType) : base(modelType)
    {
    }

    public string Name { get; set; } = string.Empty;
    public string ReturnType { get; set; } = string.Empty;
    public IEnumerable<ParameterModel> Parameters { get; set; } = [];
    public IEnumerable<MethodCall> Calls { get; set; } = [];
    public IEnumerable<LocalVariableModel> LocalVariables { get; set; } = [];
}

public record SimpleSymbol(string Name, string Kind, string? Type, string? ContainingType, string? ContainingMethod);
public record Relation(SimpleSymbol Target, List<SimpleSymbol> Symbols, List<object?> Constants);

public class TrackingResult
{
    public HashSet<SimpleSymbol> Symbols { get; } = new();
    public List<Relation> Relations { get; } = new();

    public void Add(Relation r)
    {
        Symbols.Add(r.Target);
        foreach (var s in r.Symbols)
            Symbols.Add(s);

        Relations.Add(r);
    }
}

public class CallGraph
{
    private readonly HashSet<CallEdge> _edges = new();
    private readonly HashSet<MethodModel> _nodes = new();

    public IEnumerable<MethodModel> Nodes => _nodes;
    public IEnumerable<CallEdge> Edges => _edges;

    public void AddEdge(MethodModel caller, MethodModel callee)
    {
        if (caller == null || callee == null) return;
        _nodes.Add(caller);
        _nodes.Add(callee);
        _edges.Add(new CallEdge(caller, callee));
    }
}

public record CallEdge(MethodModel Caller, MethodModel Callee)
{
    public override string ToString()
        => $"{Caller} -> {Callee}";
}

public class MethodReference
{
    public int State { get; set; }
    public long Ip { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Class { get; set; } = string.Empty;
    public string Assembly { get; set; } = string.Empty;
    public string File { get; set; } = string.Empty;
    public int Line { get; set; }
    public int Column { get; set; }
    public long Timestamp { get; set; }
}



