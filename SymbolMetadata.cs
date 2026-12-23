using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Linq;
using System.Text;

namespace Monkeymoto.SafeFunctionPointers.Generator
{
    internal readonly struct SymbolMetadata
    {
        /// <summary>
        /// Returns the function pointer (<c><see langword="delegate"/>*</c>), including type parameters.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly string FunctionPointer;
        /// <summary>
        /// Returns the calling convention portion of the function pointer (including the unmanaged calling convention, if
        /// any).
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly string FunctionPointerCallingConvention;
        /// <summary>
        /// Returns the return type of the function pointer, or <see langword="void"/> if <see cref="IsAction"/> is <see
        /// langword="true"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly string FunctionPointerReturnType;
        /// <summary>
        /// Returns the type parameter list for the function pointer (including angle-brackets and the <see
        /// cref="FunctionPointerReturnType"/>).
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly string FunctionPointerTypeParamsList;
        /// <summary>
        /// Returns the <see cref="IEquatable{T}">IEquatable&lt;<see langword="nint"/>&gt;</see> interface declaration for
        /// the target type.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly string IEquatableIntPtr;
        /// <summary>
        /// Returns the <see cref="IEquatable{T}">IEquatable&lt;<c>TSelf</c>&gt;</see> interface declaration for
        /// the target type.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly string IEquatableSelf;
        /// <summary>
        /// Returns the argument list for <c>Invoke</c> (without parentheses, excluding parameter types).
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly string InvokeArgs;
        /// <summary>
        /// Returns the parameter list for <c>Invoke</c> (without parentheses, including parameter types).
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly string InvokeParams;
        /// <summary>
        /// Returns whether this is an <c>Action</c> (<see langword="true"/>) or a <c>Func</c> (<see langword="false"/>).
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly bool IsAction;
        /// <summary>
        /// Returns whether the symbol is a target for source generation.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This returns <see langword="false"/> when the symbol is a type containing a target type.
        /// </para>
        /// </remarks>
        public readonly bool IsTarget;
        /// <summary>
        /// Returns the modifiers used to define the type (<see langword="public"/>, <see langword="private"/>, <see
        /// langword="internal"/>, <see langword="sealed"/>, etc.).
        /// </summary>
        public readonly string Modifiers;
        /// <summary>
        /// Returns the primary constructor for the target type (including parentheses).
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly string PrimaryConstructor;
        /// <summary>
        /// Returns the <see langword="return"/> keyword (including trailing space) if <see cref="IsAction"/> is <see
        /// langword="false"/>; otherwise, an empty <see langword="string"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly string ReturnKeyword;
        /// <summary>
        /// Returns the keyword(s) used to define the type (<see langword="class"/> or <see langword="struct"/>, and/or <see
        /// langword="record"/>).
        /// </summary>
        public readonly string TypeKeywords;
        /// <summary>
        /// Returns the type name of the symbol, including generic type parameters.
        /// </summary>
        public readonly string TypeNameWithGenericParams;
        /// <summary>
        /// Returns the type constraints for this symbol's generic type parameters, if any.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not populated unless <see cref="IsTarget"/> is <see langword="true"/>.
        /// </para>
        /// </remarks>
        public readonly string TypeParamsConstraints;
        /// <summary>
        /// Returns the generic type parameter list for the type (including angle-brackets).
        /// </summary>
        public readonly string TypeParamsList;

        public SymbolMetadata(INamedTypeSymbol typeSymbol, Target target, int indentLevel)
        {
            FunctionPointer = "";
            FunctionPointerCallingConvention = "";
            FunctionPointerReturnType = "";
            FunctionPointerTypeParamsList = "";
            IEquatableIntPtr = "";
            IEquatableSelf = "";
            InvokeParams = "";
            InvokeArgs = "";
            PrimaryConstructor = "";
            ReturnKeyword = "";
            TypeParamsConstraints = "";
            TypeParamsList = "";
            IsTarget = SymbolEqualityComparer.Default.Equals(typeSymbol, target.TargetType);
            IsAction = IsTarget && target.IsAction;
            Modifiers = string.Join
            (
                " ",
                typeSymbol.DeclaringSyntaxReferences
                    .Select(static x => x.GetSyntax())
                    .OfType<TypeDeclarationSyntax>()
                    .SelectMany(static x => x.Modifiers)
                    .Select(static x => x.Text)
                    .Distinct()
            );
            if (IsTarget)
            {
                if (target.CallConvs.IsDefaultOrEmpty)
                {
                    FunctionPointerCallingConvention = "unmanaged";
                }
                else if (target.CallConvs.Contains(typeof(CallConvManaged)))
                {
                    FunctionPointerCallingConvention = "managed";
                }
                else
                {
                    FunctionPointerCallingConvention =
                        $"unmanaged[{string.Join(", ", target.CallConvs.Select(static x => x.Name.Substring(8)))}]";
                }
                if (!Modifiers.Contains("unsafe"))
                {
                    Modifiers = Modifiers.Replace("partial", "unsafe partial");
                }
            }
            TypeKeywords = (typeSymbol.IsRecord ? "record " : "") + (typeSymbol.IsReferenceType ? "class" : "struct");
            if (!typeSymbol.TypeParameters.IsEmpty)
            {
                bool isUnmanaged = IsTarget && FunctionPointerCallingConvention[0] == 'u';
                var typeParamsBuilder = new StringBuilder();
                var invokeParamsBuilder = new StringBuilder();
                var invokeArgsBuilder = new StringBuilder();
                var typeParamsConstraintsBuilder = new StringBuilder();
                foreach (var typeParam in typeSymbol.TypeParameters.Take(typeSymbol.TypeParameters.Length - 1))
                {
                    AppendTypeParameter
                    (
                        typeParam.Name,
                        isUnmanaged,
                        includeInInvoke: true,
                        indentLevel + 1,
                        typeParamsBuilder,
                        typeParamsConstraintsBuilder,
                        invokeParamsBuilder,
                        invokeArgsBuilder
                    );
                }
                string lastTypeParam = typeSymbol.TypeParameters.Last().Name;
                AppendTypeParameter
                (
                    lastTypeParam,
                    isUnmanaged,
                    includeInInvoke: IsAction,
                    indentLevel + 1,
                    typeParamsBuilder,
                    typeParamsConstraintsBuilder,
                    invokeParamsBuilder,
                    invokeArgsBuilder
                );
                TypeParamsList = $"<{typeParamsBuilder}>";
                if (IsTarget)
                {
                    if (IsAction)
                    {
                        FunctionPointerReturnType = "void";
                        FunctionPointerTypeParamsList = $"<{typeParamsBuilder}, void>";
                    }
                    else
                    {
                        FunctionPointerReturnType = lastTypeParam;
                        FunctionPointerTypeParamsList = TypeParamsList;
                        ReturnKeyword = "return ";
                    }
                    InvokeParams = invokeParamsBuilder.ToString();
                    InvokeArgs = invokeArgsBuilder.ToString();
                    TypeParamsConstraints = typeParamsConstraintsBuilder.ToString();
                }
            }
            else if (IsTarget)
            {
                FunctionPointerReturnType = "void";
                FunctionPointerTypeParamsList = "<void>";
                InvokeParams = "";
                InvokeArgs = "";
            }
            TypeNameWithGenericParams = $"{typeSymbol.Name}{TypeParamsList}";
            if (IsTarget)
            {
                FunctionPointer = $"delegate* {FunctionPointerCallingConvention}{FunctionPointerTypeParamsList}";
                IEquatableIntPtr = new StringBuilder(",")
                    .AppendLine()
                    .AppendIndented("global::System.IEquatable<nint>", indentLevel + 1)
                    .ToString();
                IEquatableSelf = new StringBuilder(" :")
                    .AppendLine()
                    .AppendIndented($"global::System.IEquatable<{TypeNameWithGenericParams}>", indentLevel + 1)
                    .ToString();
                PrimaryConstructor = $"({FunctionPointer} ptr)";
            }
        }

        private static void AppendTypeParameter
        (
            string name,
            bool isUnmanaged,
            bool includeInInvoke,
            int indentLevel,
            StringBuilder typeParamsBuilder,
            StringBuilder typeParamsConstraintsBuilder,
            StringBuilder invokeParamsBuilder,
            StringBuilder invokeArgsBuilder
        )
        {
            if (typeParamsBuilder.Length != 0)
            {
                _ = typeParamsBuilder.Append(", ");
            }
            _ = typeParamsBuilder.Append(name);
            if (isUnmanaged)
            {
                _ = typeParamsConstraintsBuilder.AppendLine().AppendIndented($"where {name} : unmanaged", indentLevel);
            }
            if (!includeInInvoke)
            {
                return;
            }
            string? paramName;
            if (char.IsLower(name[0]))
            {
                paramName = $"_{name}";
            }
            else
            {
                paramName = $"{char.ToLower(name[0])}{name.Substring(1)}";
            }
            if (invokeParamsBuilder.Length != 0)
            {
                _ = invokeParamsBuilder.Append(", ");
            }
            _ = invokeParamsBuilder.Append($"{name} {paramName}");
            if (invokeArgsBuilder.Length != 0)
            {
                _ = invokeArgsBuilder.Append(", ");
            }
            _ = invokeArgsBuilder.Append(paramName);
        }
    }
}
