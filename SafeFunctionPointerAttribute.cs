#pragma warning disable IDE0001 // Simplify names
using Attribute = global::System.Attribute;
using AttributeTargets = global::System.AttributeTargets;
using AttributeUsage = global::System.AttributeUsageAttribute;
using EmbeddedAttribute = global::Microsoft.CodeAnalysis.EmbeddedAttribute;
using Type = global::System.Type;
#pragma warning restore IDE0001 // Simplify names

#nullable enable

namespace Monkeymoto.SafeFunctionPointers.Generator
{
    [AttributeUsage(AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
    [Embedded]
    internal sealed class SafeFunctionPointerAttribute : Attribute
    {
        public required Type?[]? CallConvs { get; init; }
        public required bool IsAction { get; init; }
    }
}

#nullable restore
