using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SharpInsights.Mvp.Analyzers.Parsers;

public class ClassParser
{
    private readonly SemanticModel _semanticModel;

    public ClassParser(SemanticModel? semanticModel)
    {
        ArgumentNullException.ThrowIfNull(semanticModel, nameof(semanticModel));
        _semanticModel = semanticModel;
    }
    
    public IEnumerable<ClassModel> Parse(BaseNamespaceDeclarationSyntax ns)
    {
        var classes = new List<TypeDeclarationSyntax>();
        classes.AddRange(ns.DescendantNodes().OfType<TypeDeclarationSyntax>());

        foreach (var cls in classes)
        {
            var tracker = new ValueTracker(_semanticModel);
            tracker.Visit(cls);

            var classSymbol = _semanticModel.GetDeclaredSymbol(cls);
            var classModel = new ClassModel
            {
                Name = cls.Identifier.Text,
                Namespace = ns.Name.ToString(),
                IsAbstract = cls.Modifiers.Any(SyntaxKind.AbstractKeyword),
                IsStatic = cls.Modifiers.Any(SyntaxKind.StaticKeyword),
                IsSealed = cls.Modifiers.Any(SyntaxKind.SealedKeyword),
                IsPartial = cls.Modifiers.Any(SyntaxKind.PartialKeyword),
                BaseClasses = cls.BaseList?.Types
                    .Select(t => t.ToString()).ToList() ?? new List<string>(),
                Interfaces = cls.BaseList?.Types
                    .Select(t => t.ToString()).ToList() ?? new List<string>(),
                Tracking = tracker.Result
            };

            // Propriedades
            var properties = PropertyParser(cls);
            classModel.Properties = properties;

            // Eventos
            var events = EventsParser(cls);
            classModel.Events = events;

            // Métodos
            var methodParser = new MethodParser(_semanticModel);
            var symbols = cls.DescendantNodes().OfType<MethodDeclarationSyntax>();
            classModel.Methods = methodParser.Parse(symbols);

            yield return classModel;
        }
    }

    private IEnumerable<PropertyModel> PropertyParser(TypeDeclarationSyntax cls)
    {
        var properties = cls.DescendantNodes()
                            .OfType<PropertyDeclarationSyntax>();

        foreach (var prop in properties)
        {
            yield return new PropertyModel
            {
                Name = prop.Identifier.Text,
                Type = prop.Type.ToString(),
                IsStatic = prop.Modifiers.Any(SyntaxKind.StaticKeyword),
                IsVirtual = prop.Modifiers.Any(SyntaxKind.VirtualKeyword),
                IsAbstract = prop.Modifiers.Any(SyntaxKind.AbstractKeyword),
                IsOverride = prop.Modifiers.Any(SyntaxKind.OverrideKeyword)
            };
        }
    }

    private IEnumerable<EventModel> EventsParser(TypeDeclarationSyntax cls)
    {
        // Eventos
        var events = cls.DescendantNodes().OfType<EventDeclarationSyntax>();
        foreach (var ev in events)
        {
            var eventModel = new EventModel
            {
                Name = ev.Identifier.Text,
                Type = ev.Type.ToString()
            };

            yield return eventModel;
        }

        var eventFields = cls.DescendantNodes().OfType<EventFieldDeclarationSyntax>();
        foreach (var evField in eventFields)
        {
            foreach (var variable in evField.Declaration.Variables)
            {
                var eventModel = new EventModel
                {
                    Name = variable.Identifier.Text,
                    Type = evField.Declaration.Type.ToString()
                };

                yield return eventModel;
            }
        }
    }
}
