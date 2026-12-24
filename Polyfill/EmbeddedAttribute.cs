#if !NET10_0_OR_GREATER

#pragma warning disable IDE0130 // Namespace does not match folder structure

using System;

namespace Microsoft.CodeAnalysis
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = false)]
    [Embedded]
    internal sealed partial class EmbeddedAttribute : Attribute { }
}

#pragma warning restore IDE0130 // Namespace does not match folder structure

#endif // !NET10_0_OR_GREATER
