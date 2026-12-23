using Microsoft.CodeAnalysis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Monkeymoto.SafeFunctionPointers.Generator
{
    internal sealed class NamedTypeSymbolInheritanceList :
        IEnumerable<INamedTypeSymbol>,
        IEquatable<NamedTypeSymbolInheritanceList>
    {
        private readonly ImmutableArray<INamedTypeSymbol> inheritanceList;

        public INamespaceSymbol ContainingNamespace => TopLevelType.ContainingNamespace;
        public INamedTypeSymbol LastDescendantType => inheritanceList[inheritanceList.Length - 1];
        public INamedTypeSymbol TopLevelType => inheritanceList[0];

        public static bool operator ==(NamedTypeSymbolInheritanceList? left, NamedTypeSymbolInheritanceList? right)
        {
            return left?.Equals(right) ?? right is null;
        }

        public static bool operator !=(NamedTypeSymbolInheritanceList? left, NamedTypeSymbolInheritanceList? right)
        {
            return !(left == right);
        }

        public NamedTypeSymbolInheritanceList(INamedTypeSymbol typeSymbol)
        {
            List<INamedTypeSymbol> temp = [typeSymbol];
            for (var parent = typeSymbol.ContainingType; parent is not null; parent = parent.ContainingType)
            {
                temp.Insert(0, parent);
            }
            inheritanceList = [.. temp];
        }

        public bool All(Func<INamedTypeSymbol, bool> predicate)
        {
            return ((IEnumerable<INamedTypeSymbol>)this).All(predicate);
        }

        public bool Any(Func<INamedTypeSymbol, bool> predicate)
        {
            return ((IEnumerable<INamedTypeSymbol>)this).Any(predicate);
        }

        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            return obj is NamedTypeSymbolInheritanceList other && Equals(other);
        }

        public bool Equals([NotNullWhen(true)] NamedTypeSymbolInheritanceList? other)
        {
            return other is not null && SymbolEqualityComparer.Default.Equals(LastDescendantType, other.LastDescendantType);
        }

        public IEnumerator<INamedTypeSymbol> GetEnumerator()
        {
            return ((IEnumerable<INamedTypeSymbol>)inheritanceList).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)inheritanceList).GetEnumerator();
        }

        public override int GetHashCode()
        {
            return SymbolEqualityComparer.Default.GetHashCode(LastDescendantType);
        }

        public bool IsLastDescendantType(INamedTypeSymbol typeSymbol)
        {
            return SymbolEqualityComparer.Default.Equals(typeSymbol, LastDescendantType);
        }
    }
}
