#if !NET7_0_OR_GREATER

#pragma warning disable IDE0130 // Namespace does not match folder structure

using Microsoft.CodeAnalysis;

namespace System.Diagnostics
{
    /// <summary>
    /// Exception thrown when the program executes an instruction that was thought to be unreachable.
    /// </summary>
    [Embedded]
    internal sealed class UnreachableException : Exception
    {
        public UnreachableException() : base("The program executed an instruction that was thought to be unreachable.") { }

        public UnreachableException(string? message) : base(message) { }

        public UnreachableException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}

#pragma warning restore IDE0130 // Namespace does not match folder structure

#endif // !NET7_0_OR_GREATER
