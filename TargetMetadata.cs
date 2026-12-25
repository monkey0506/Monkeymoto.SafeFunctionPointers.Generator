using Microsoft.CodeAnalysis;
using System;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace Monkeymoto.SafeFunctionPointers.Generator
{
    /// <summary>
    /// Represents metadata for a type tagged with the <see cref="SafeFunctionPointerAttribute"/>.
    /// </summary>
    internal sealed class TargetMetadata : NamedTypeSymbolMetadata
    {
        /// <summary>
        /// Returns the types used to represent the calling convention(s), as specified in <see
        /// cref="SafeFunctionPointerAttribute"/>.
        /// </summary>
        public ImmutableArray<string> CallConvs { get; private init; }
        /// <summary>
        /// Returns the function pointer type (<c><see langword="delegate"/>*</c>) including calling convention and type
        /// parameters.
        /// </summary>
        public string FunctionPointer { get; private init; }
        /// <summary>
        /// Returns the calling convention of the function pointer, including the unmanaged calling convention if any.
        /// </summary>
        public string FunctionPointerCallingConvention { get; private init; }
        /// <summary>
        /// Returns the return type of the function pointer, or <see langword="void"/> if <see cref="IsAction"/> is <see
        /// langword="true"/>.
        /// </summary>
        public string FunctionPointerReturnType { get; private init; }
        /// <summary>
        /// Returns the type parameter list for the function pointer, including angle brackets and the <see
        /// cref="FunctionPointerReturnType"/>.
        /// </summary>
        public string FunctionPointerTypeParams { get; private init; }
        /// <summary>
        /// Returns the <see cref="IEquatable{T}">IEquatable&lt;<see langword="nint"/>&gt;</see> interface declaration for
        /// the target type, including leading and trailing trivia.
        /// </summary>
        public string IEquatableIntPtrDeclaration { get; private init; }
        /// <summary>
        /// Returns the <see cref="IEquatable{T}">IEquatable&lt;<c>TSelf</c>&gt;</see> interface declaration for the target
        /// type, including leading and trailing trivia.
        /// </summary>
        public string IEquatableSelfDeclaration { get; private init; }
        /// <summary>
        /// Returns the argument list for <c>Invoke</c>, without parentheses or parameter types.
        /// </summary>
        public string InvokeArgs { get; private init; }
        /// <summary>
        /// Returns the parameter list for <c>Invoke</c>, without parentheses, including parameter types.
        /// </summary>
        public string InvokeParams { get; private init; }
        /// <summary>
        /// Returns whether this is an <c>Action</c> (<see langword="true"/>) or a <c>Func</c> (<see langword="false"/>)
        /// style pointer.
        /// </summary>
        public bool IsAction { get; private init; }
        /// <summary>
        /// Returns whether the function pointer has an unmanaged calling convention.
        /// </summary>
        public bool IsUnmanaged { get; private init; }
        /// <summary>
        /// Returns the primary constructor for the target type, including parentheses.
        /// </summary>
        public string PrimaryConstructor { get; private init; }
        /// <summary>
        /// Returns the <see langword="return"/> keyword, including trailing trivia, if <see cref="IsAction"/> is <see
        /// langword="false"/>; otherwise, an empty <see langword="string"/>.
        /// </summary>
        public string ReturnKeyword { get; private init; }
        /// <summary>
        /// Returns the type constraints for the target type's generic type parameters, if any.
        /// </summary>
        public string TypeParamsConstraints { get; private init; }

        public TargetMetadata(INamedTypeSymbol typeSymbol, ImmutableArray<INamedTypeSymbol> callConvs, bool isAction) :
            base(typeSymbol)
        {
            CallConvs = [.. (callConvs.IsDefault ? [] : callConvs).Select(static x => x.Name)];
            IsAction = isAction;
            if (callConvs.IsDefaultOrEmpty)
            {
                FunctionPointerCallingConvention = "unmanaged";
                IsUnmanaged = true;
            }
            else if (CallConvs.Contains(nameof(CallConvManaged)))
            {
                FunctionPointerCallingConvention = "managed";
                IsUnmanaged = false;
            }
            else
            {
                FunctionPointerCallingConvention =
                    $"unmanaged[{string.Join(", ", callConvs.Select(static x => x.Name.Substring("CallConv".Length)))}]";
                IsUnmanaged = true;
            }
            if (typeSymbol.IsGenericType)
            {
                var invokeParamNames = typeSymbol.TypeParameters.Select
                (
                    static x =>
                    {
                        var name = x.Name;
                        if (char.IsLower(name[0]))
                        {
                            return $"_{name}";
                        }
                        return $"{char.ToLower(name[0])}{name.Substring(1)}";
                    }
                );
                if (IsAction)
                {
                    FunctionPointerReturnType = "void";
                    FunctionPointerTypeParams = TypeParams.Replace(">", ", void>");
                    InvokeArgs = string.Join(", ", invokeParamNames);
                    InvokeParams = string.Join
                    (
                        ", ",
                        typeSymbol.TypeParameters.Zip
                        (
                            invokeParamNames,
                            static (typeParam, invokeParamName) => $"{typeParam.Name} {invokeParamName}"
                        )
                    );
                    ReturnKeyword = "";
                }
                else
                {
                    FunctionPointerReturnType = typeSymbol.TypeParameters.Last().ToString();
                    FunctionPointerTypeParams = TypeParams;
                    int invokeParamCount = typeSymbol.TypeParameters.Length - 1;
                    InvokeArgs = string.Join(", ", invokeParamNames.Take(invokeParamCount));
                    InvokeParams = string.Join
                    (
                        ", ",
                        typeSymbol.TypeParameters.Take(invokeParamCount).Zip
                        (
                            invokeParamNames.Take(invokeParamCount),
                            static (typeParam, invokeParamName) => $"{typeParam.Name} {invokeParamName}"
                        )
                    );
                    ReturnKeyword = "return ";
                }
                if (IsUnmanaged)
                {
                    var sb = new StringBuilder();
                    foreach (var typeParam in typeSymbol.TypeParameters)
                    {
                        _ = sb
                            .AppendLine()
                            .AppendIndented($"where {typeParam.Name} : unmanaged", IndentLevel + 1);
                    }
                    TypeParamsConstraints = sb.ToString();
                }
                else
                {
                    TypeParamsConstraints = "";
                }
            }
            else
            {
                FunctionPointerReturnType = "void";
                FunctionPointerTypeParams = "<void>";
                InvokeArgs = "";
                InvokeParams = "";
                ReturnKeyword = "";
                TypeParamsConstraints = "";
            }
            FunctionPointer = $"delegate* {FunctionPointerCallingConvention}{FunctionPointerTypeParams}";
            PrimaryConstructor = $"({FunctionPointer} ptr)";
            IEquatableIntPtrDeclaration = new StringBuilder(",")
                .AppendLine()
                .AppendIndented("global::System.IEquatable<nint>", IndentLevel + 1)
                .ToString();
            IEquatableSelfDeclaration = new StringBuilder(" :")
                .AppendLine()
                .AppendIndented($"global::System.IEquatable<{TypeNameWithGenericParams}>", IndentLevel + 1)
                .ToString();
        }
    }
}
