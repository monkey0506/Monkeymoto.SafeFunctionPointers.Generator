using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace Monkeymoto.SafeFunctionPointers.Generator
{
    /// <summary>
    /// Represents metadata for a type tagged with the <see cref="SafeFunctionPointerAttribute"/>, or one of its containing
    /// types.
    /// </summary>
    internal class NamedTypeSymbolMetadata : MetadataOrDiagnosticsBase
    {
        /// <summary>
        /// Returns the metadata for the type that created this instance, or <see langword="null"/> if the type is a target
        /// for source generation.
        /// </summary>
        public NamedTypeSymbolMetadata? Child { get; private init; }
        /// <summary>
        /// Returns the containing namespace, or an empty <see langword="string"/> if there is none.
        /// </summary>
        public string ContainingNamespace { get; private init; }
        /// <summary>
        /// Returns the type name, including generic type arguments and any containing types. Does not contain namespace.
        /// </summary>
        public string FullTypeName { get; private init; }
        /// <summary>
        /// Returns the base indent level used when generating source for this type.
        /// </summary>
        public int IndentLevel { get; private init; }
        /// <summary>
        /// Returns whether this type is contained in a namespace.
        /// </summary>
        public bool IsContainedInNamespace { get; private init; }
        /// <summary>
        /// Returns whether this type is a <see langword="file"/>-local type.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This only checks if the current type is declared with the <see langword="file"/> accessibility modifier. If this
        /// type is not a top-level type, this will always return <see langword="false"/>. Use <see cref="TopLevelType"/> to
        /// check if the top-level type is file-local.
        /// </para>
        /// </remarks>
        public bool IsFileLocal { get; private init; }
        /// <summary>
        /// Returns whether the symbol is a <see langword="partial"/> type.
        /// </summary>
        public bool IsPartial { get; private init; }
        /// <summary>
        /// Returns the modifiers used to define the type, such as <see langword="public"/>, <see langword="class"/>, <see
        /// langword="struct"/>, <see langword="partial"/>, (etc.).
        /// </summary>
        public ImmutableArray<string> Modifiers { get; private init; }
        /// <summary>
        /// Returns the full text of all <see cref="Modifiers"/>.
        /// </summary>
        public string ModifierText { get; private init; }
        /// <summary>
        /// Returns the metadata for the containing type, or <see langword="null"/> if this is a top-level type.
        /// </summary>
        public NamedTypeSymbolMetadata? Parent { get; private init; }
        /// <summary>
        /// Returns the <see langword="readonly"/> keyword with trailing trivia if the type is a <see langword="struct"/>;
        /// otherwise, returns an empty <see langword="string"/>.
        /// </summary>
        public string ReadonlyKeyword { get; private init; }
        /// <summary>
        /// Returns the metadata for the target type.
        /// </summary>
        public TargetMetadata Target { get; private init; }
        /// <summary>
        /// Returns the metadata for the top-level type containing this type.
        /// </summary>
        public NamedTypeSymbolMetadata TopLevelType { get; private init; }
        /// <summary>
        /// Returns the keyword(s) used to define the type (<see langword="record"/>, <see langword="class"/>, and/or <see
        /// langword="struct"/>.
        /// </summary>
        public string TypeKeywords { get; private init; }
        /// <summary>
        /// Returns the simple type name, excluding any generic parameters.
        /// </summary>
        public string TypeName { get; private init; }
        /// <summary>
        /// Returns the type name of the symbol, including generic type parameters.
        /// </summary>
        public string TypeNameWithGenericParams { get; private init; }
        /// <summary>
        /// Returns the generic type parameter list for the type (if any), including angle brackets.
        /// </summary>
        public string TypeParams { get; private init; }

        private protected NamedTypeSymbolMetadata(INamedTypeSymbol typeSymbol) : this(typeSymbol, null) { }

        private NamedTypeSymbolMetadata(INamedTypeSymbol typeSymbol, NamedTypeSymbolMetadata? child)
        {
            Child = child;
            var containingNamespace = typeSymbol.ContainingNamespace;
            if (containingNamespace is not null)
            {
                ContainingNamespace = containingNamespace.ToString();
                IsContainedInNamespace = true;
            }
            else
            {
                ContainingNamespace = "";
                IsContainedInNamespace = false;
            }
            FullTypeName = typeSymbol.ToDisplayString
            (
                new SymbolDisplayFormat
                (
                    typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
                    genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters
                )
            );
            IsFileLocal = typeSymbol.IsFileLocal;
            if (typeSymbol.DeclaringSyntaxReferences.IsDefaultOrEmpty)
            {
                Modifiers = [];
                ModifierText = "";
                IsPartial = false;
            }
            else
            {
                var arrayBuilder = ImmutableArray.CreateBuilder<string>();
                var stringBuilder = new StringBuilder();
                var modifiers = typeSymbol.DeclaringSyntaxReferences
                    .Select(static x => x.GetSyntax())
                    .OfType<BaseTypeDeclarationSyntax>()
                    .SelectMany(static x => x.Modifiers)
                    .Distinct();
                bool hasUnsafe = false;
                IsPartial = false;
                foreach (var modifier in modifiers)
                {
                    if (modifier.IsKind(SyntaxKind.PartialKeyword))
                    {
                        IsPartial = true;
                        continue;
                    }
                    if (modifier.IsKind(SyntaxKind.UnsafeKeyword))
                    {
                        hasUnsafe = true;
                    }
                    var text = modifier.ToString();
                    arrayBuilder.Add(text);
                    _ = stringBuilder.AppendIfNotEmpty(' ').Append(text);

                }
                if (IsPartial)
                {
                    var partial = "partial";
                    if (this is TargetMetadata && !hasUnsafe)
                    {
                        partial = "unsafe partial";
                    }
                    arrayBuilder.Add(partial);
                    _ = stringBuilder.AppendIfNotEmpty(' ').Append(partial);
                }
                Modifiers = arrayBuilder.ToImmutable();
                ModifierText = stringBuilder.ToString();
            }
            ReadonlyKeyword = typeSymbol.IsValueType ? "readonly " : "";
            TypeKeywords = $"{(typeSymbol.IsRecord ? "record" : "")}{(typeSymbol.IsReferenceType ? "class" : "struct")}";
            TypeName = typeSymbol.Name;
            TypeParams = "";
            if (typeSymbol.IsGenericType)
            {
                TypeParams = $"<{string.Join(", ", typeSymbol.TypeParameters)}>";
            }
            TypeNameWithGenericParams = $"{TypeName}{TypeParams}";
            Parent = null;
            if (typeSymbol.ContainingType is not null)
            {
                Parent = new(typeSymbol.ContainingType, this);
            }
            var target = this;
            while (target.Child is not null)
            {
                target = target.Child;
            }
            Target = (TargetMetadata)target;
            TopLevelType = this;
            IndentLevel = IsContainedInNamespace ? 1 : 0;
            while (TopLevelType.Parent is not null)
            {
                TopLevelType = TopLevelType.Parent;
                ++IndentLevel;
            }
        }
    }
}
