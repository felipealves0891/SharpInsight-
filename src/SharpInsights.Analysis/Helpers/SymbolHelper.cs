using Microsoft.CodeAnalysis;
using SharpInsights.Analysis.Components.ValueTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Helpers
{
    public static class SymbolHelper
    {
        public static SimpleSymbol ToSimple(this ISymbol symbol)
        {
            var kind = symbol.Kind.ToString(); // Local, Parameter, Field...
            var type = (symbol as ILocalSymbol)?.Type.Name
                    ?? (symbol as IParameterSymbol)?.Type.Name
                    ?? (symbol as IFieldSymbol)?.Type.Name
                    ?? (symbol as IPropertySymbol)?.Type.Name
                    ?? null;

            var containingNamespace = (symbol.ContainingNamespace?.ToDisplayString() ?? "").Replace("<", "").Replace(">", "");
            var containingType = (symbol.ContainingType?.ToDisplayString() ?? "").Replace("<", "").Replace(">", "");
            var containingMethod = symbol.ContainingSymbol is IMethodSymbol m ? m.Name.Replace("<", "").Replace(">", "") : null;
            var name = symbol.Name.Replace("<", "").Replace(">", "");

            return new SimpleSymbol(
                Guid.NewGuid().ToString().Substring(0, 6),
                symbol.Name,
                kind,
                type,
                containingNamespace,
                containingType,
                containingMethod);
        }
    }
}
