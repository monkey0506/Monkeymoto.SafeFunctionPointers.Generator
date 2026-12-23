#if !NET7_0_OR_GREATER

#pragma warning disable IDE0130 // Namespace does not match folder structure

using Microsoft.CodeAnalysis;

namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    [Embedded]
    internal sealed class CompilerFeatureRequiredAttribute(string featureName) : Attribute
    {
        public const string RefStructs = nameof(RefStructs);
        public const string RequiredMembers = nameof(RequiredMembers);

        public string FeatureName { get; } = featureName;
        public bool IsOptional { get; init; }
    }
}

#pragma warning restore IDE0130 // Namespace does not match folder structure

#endif // !NET7_0_OR_GREATER
