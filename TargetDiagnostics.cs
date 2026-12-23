using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace Monkeymoto.SafeFunctionPointers.Generator
{
    /// <summary>
    /// Represents a class containing diagnostics that were produced from a target type.
    /// </summary>
    /// <param name="diagnostics">The diagnostics that were produced.</param>
    internal sealed class TargetDiagnostics(ImmutableArray<Diagnostic> diagnostics) : MetadataOrDiagnosticsBase
    {
        /// <summary>
        /// Returns the diagnostics produced from the target type.
        /// </summary>
        public ImmutableArray<Diagnostic> Diagnostics { get; } = diagnostics;
    }
}
