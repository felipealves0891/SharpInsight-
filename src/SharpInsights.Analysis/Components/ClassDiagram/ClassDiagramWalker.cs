using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SharpInsights.Analysis.Components.ClassDiagram.Models;
using SharpInsights.Analysis.Helpers;

namespace SharpInsights.Analysis.Components.ClassDiagram
{
    public class ClassDiagramWalker : BaseNodeHandler
    {
        private readonly Dictionary<string, Class> _classes;
        private readonly Class _class;
        private string? _project;

        public ClassDiagramWalker() 
        {
            _classes = new();
            _class = new Class();
        }

        public override (string Key, object Data) GetData(Solution solution)
        {
            return (Constants.ComponentClassDiagramName, new Diagram("Class Diagram", _classes));
        }

        public override ValueTask StartProject(Project project, CancellationToken token = default)
        {
            _project = project.Name;
            return base.StartProject(project, token);
        }

        public override ValueTask EndProject(Project project, CancellationToken token = default)
        {
            _project = null;
            return base.EndProject(project, token);
        }

        public override void RegisterHandle(IAnalysisWalker analysis)
        {
            analysis.HandleBefore([
                SyntaxKind.ClassDeclaration,
                SyntaxKind.InterfaceDeclaration,
                SyntaxKind.EnumDeclaration,
                SyntaxKind.StructDeclaration,
            ], (model, node) => ProxyHelper.Call<BaseTypeDeclarationSyntax>(model, node, StartClassDeclaration));

            analysis.HandleNext([
                SyntaxKind.ClassDeclaration,
                SyntaxKind.InterfaceDeclaration,
                SyntaxKind.EnumDeclaration,
                SyntaxKind.StructDeclaration,
            ], (model, node) => ProxyHelper.Call<BaseTypeDeclarationSyntax>(model, node, EndClassDeclaration));

            analysis.HandleBefore(SyntaxKind.FieldDeclaration,
                (model, node) => ProxyHelper.Call<FieldDeclarationSyntax>(model, node, HandleFieldDeclaration));

            analysis.HandleBefore(SyntaxKind.PropertyDeclaration,
                (model, node) => ProxyHelper.Call<PropertyDeclarationSyntax>(model, node, HandlePropertyDeclaration));

            analysis.HandleBefore(SyntaxKind.MethodDeclaration,
                (model, node) => ProxyHelper.Call<MethodDeclarationSyntax>(model, node, HandleMethodDeclaration));

            analysis.HandleBefore(SyntaxKind.ConstructorDeclaration,
                (model, node) => ProxyHelper.Call<ConstructorDeclarationSyntax>(model, node, HandleConstructorDeclaration));
        }

        private void StartClassDeclaration(SemanticModel semanticModel, BaseTypeDeclarationSyntax node)
        {
            var symbol = semanticModel.GetDeclaredSymbol(node);
            if (symbol is null)
                return;

            _class.Clear();
            _class.Name = symbol.ToDisplayString();
            _class.Namespace = symbol.ContainingNamespace.ToDisplayString().Replace("<", "").Replace(">", "").Replace(" ", "_");
            _class.Project = _project;
            _class.Interfaces = symbol.Interfaces.Select(x => x.ToDisplayString()).ToList();
            _class.Type = node.Kind() switch 
            { 
                SyntaxKind.InterfaceDeclaration => "<<Interface>>",
                SyntaxKind.EnumDeclaration => "<<Enum>>",
                SyntaxKind.StructDeclaration => "<<Struct>>",
                SyntaxKind.RecordDeclaration => "<<Record>>",
                _ => ""
            };

            var baseType = symbol.BaseType;
            if (baseType is not null && baseType.SpecialType == SpecialType.None)
                _class.Base = baseType.ToDisplayString();
        }

        private void EndClassDeclaration(SemanticModel model, BaseTypeDeclarationSyntax syntax)
        {
            string[] keys = [_class.Name, .._class.Interfaces];
            foreach (var key in keys)
            {
                string name = key;
                var courter = 0;
                while (true)
                {
                    if (!_classes.ContainsKey(name))
                    {
                        _classes.Add(name, _class.Clone());
                        break;
                    }

                    courter++;
                    name = $"{_class.Name}_{courter}";
                }
            }

        }

        private void HandleFieldDeclaration(SemanticModel model, FieldDeclarationSyntax syntax)
        {
            var name = syntax.Declaration.Variables.First().Identifier.Text;
            var type = syntax.Declaration.Type.ToString();
            var visibility = ToVisibility(syntax.Modifiers);

            var symbol = model.GetDeclaredSymbol(syntax.Declaration.Variables.First()) as IFieldSymbol;
            var typeInfo = TypeResolver(syntax.Declaration.Type, symbol?.Type);
            _class.Attributes.Add(new AttributeElement(name, typeInfo.Type, typeInfo.Array, typeInfo.Generics, visibility));
        }

        private void HandlePropertyDeclaration(SemanticModel model, PropertyDeclarationSyntax syntax)
        {
            var name = syntax.Identifier.Text;
            var visibility = ToVisibility(syntax.Modifiers);

            var symbol = model.GetDeclaredSymbol(syntax);
            var typeInfo = TypeResolver(syntax.Type, symbol?.Type);
            _class.Attributes.Add(new AttributeElement(name, typeInfo.Type, typeInfo.Array, typeInfo.Generics, visibility));
        }

        private void HandleMethodDeclaration(SemanticModel model, MethodDeclarationSyntax syntax)
        {
            var name = syntax.Identifier.Text;
            var returnType = syntax.ReturnType.ToString();
            var visibility = ToVisibility(syntax.Modifiers);
            var parameters = new List<AttributeElement>();

            foreach (var item in syntax.ParameterList.Parameters)
            {
                var parameterName = item.Identifier.Text;
                var symbol = model.GetDeclaredSymbol(item);
                var typeInfo = TypeResolver(item.Type, symbol?.Type);
                parameters.Add(new AttributeElement(parameterName, typeInfo.Type, typeInfo.Array, typeInfo.Generics, visibility));
            }

            _class.Methods.Add(new (name, returnType, visibility) 
            { 
                Parameters = parameters
            });
        }

        private void HandleConstructorDeclaration(SemanticModel model, ConstructorDeclarationSyntax syntax)
        {
            var name = ".ctor";
            var returnType = "void";
            var visibility = ToVisibility(syntax.Modifiers);
            var parameters = new List<AttributeElement>();
            foreach (var item in syntax.ParameterList.Parameters)
            {
                var parameterName = item.Identifier.Text;
                var symbol = model.GetDeclaredSymbol(item);
                var typeInfo = TypeResolver(item.Type, symbol?.Type);
                parameters.Add(new AttributeElement(parameterName, typeInfo.Type, typeInfo.Array, typeInfo.Generics, visibility));
            }

            _class.Methods.Add(new(name, returnType, visibility)
            {
                Parameters = parameters
            });
        }

        private (string Type, bool Array, string[] Generics) TypeResolver(TypeSyntax? syntax, ITypeSymbol? symbol) 
        {
            if (syntax is null) return ("var", false, []);

            string[] generics = [];
            bool isArray = TypeHelper.IsEnumerableType(symbol);
            string type = symbol is null ? syntax.ToFullString() : symbol.ToDisplayString();

            if (symbol is INamedTypeSymbol typeSymbol
                && typeSymbol.IsGenericType
                && typeSymbol.TypeParameters.Any())
            {
                generics = typeSymbol.TypeArguments
                    .Select(x => x.ToDisplayString())
                    .ToArray();
            }

            return (type, isArray, generics);

        }


        private Visibility ToVisibility(SyntaxTokenList tokens) 
        {
            foreach (var token in tokens)
            {
                if (token.IsKind(SyntaxKind.PublicKeyword))
                    return Visibility.Public;
                else if(token.IsKind(SyntaxKind.PrivateKeyword))
                    return Visibility.Private;
                else if (token.IsKind(SyntaxKind.InternalKeyword))
                    return Visibility.Internal;
                else if(token.IsKind(SyntaxKind.ProtectedKeyword))
                    return Visibility.Protected;
            }

            return Visibility.Public;
        }

    }
}
