using Microsoft.CodeAnalysis;
using System;
using System.Collections.Immutable;

namespace Monkeymoto.SafeFunctionPointers.Generator
{
    internal readonly record struct Target
    {
        public static readonly Target None = new()
        {
            CallConvs = [],
            Diagnostics = [],
            InheritanceList = default!,
            IsAction = default
        };

        public required ImmutableArray<Type> CallConvs { get; init; }
        public required ImmutableArray<Diagnostic> Diagnostics { get; init; }
        public required NamedTypeSymbolInheritanceList InheritanceList { get; init; }
        public required bool IsAction { get; init; }
        public INamedTypeSymbol TargetType => InheritanceList?.LastDescendantType!;

        public bool Equals(Target other)
        {
            return SymbolEqualityComparer.Default.Equals(TargetType, other.TargetType);
        }

        public override int GetHashCode()
        {
            return SymbolEqualityComparer.Default.GetHashCode(TargetType);
        }
    }
}
