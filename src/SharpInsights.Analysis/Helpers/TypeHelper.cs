using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpInsights.Analysis.Helpers
{
    public static class TypeHelper
    {
        public static SpecialType CollectionTypes
            => SpecialType.System_Array
             | SpecialType.System_Collections_Generic_ICollection_T
             | SpecialType.System_Collections_Generic_IEnumerable_T
             | SpecialType.System_Collections_Generic_IEnumerator_T
             | SpecialType.System_Collections_Generic_IList_T
             | SpecialType.System_Collections_Generic_IReadOnlyCollection_T
             | SpecialType.System_Collections_Generic_IReadOnlyList_T
             | SpecialType.System_Collections_IEnumerable
             | SpecialType.System_Collections_IEnumerator;
            

        public static bool IsArrayType(this ITypeSymbol? symbol)
        {
            return symbol is not null && symbol is IArrayTypeSymbol;
        }

        public static bool IsEnumerableType(this ITypeSymbol? symbol)
        {
            if(symbol is null)
                return false;

            if (IsArrayType(symbol))
                return true;

            return symbol.AllInterfaces.Any(i => (CollectionTypes & i.SpecialType) == i.SpecialType)
                            || (CollectionTypes & symbol.SpecialType) == symbol.SpecialType;

        }
    }
}
