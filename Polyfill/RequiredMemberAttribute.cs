#if !NET7_0_OR_GREATER

#pragma warning disable IDE0130 // Namespace does not match folder structure

using Microsoft.CodeAnalysis;

namespace System.Runtime.CompilerServices
{
    [AttributeUsage
    (
        AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field | AttributeTargets.Property,
        AllowMultiple = false,
        Inherited = false
    )]
    [Embedded]
    internal sealed class RequiredMemberAttribute : Attribute { }
}

#pragma warning restore IDE0130 // Namespace does not match folder structure

#endif // !NET7_0_OR_GREATER
