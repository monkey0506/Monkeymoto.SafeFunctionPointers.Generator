#if !NET7_0_OR_GREATER

#pragma warning disable IDE0130 // Namespace does not match folder structure

using Microsoft.CodeAnalysis;

namespace System.Diagnostics.CodeAnalysis
{
    [AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false, Inherited = false)]
    [Embedded]
    internal sealed class SetsRequiredMembersAttribute : Attribute { }
}

#pragma warning restore IDE0130 // Namespace does not match folder structure

#endif // !NET7_0_OR_GREATER
