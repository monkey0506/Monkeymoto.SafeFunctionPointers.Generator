#if !NET5_0_OR_GREATER

#pragma warning disable IDE0130 // Namespace does not match folder structure

using Microsoft.CodeAnalysis;

namespace System.Runtime.CompilerServices
{
    [Embedded]
    internal static class IsExternalInit { }
}

#pragma warning restore IDE0130 // Namespace does not match folder structure

#endif // !NET5_0_OR_GREATER
