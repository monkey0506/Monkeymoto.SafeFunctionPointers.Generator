using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;

namespace Monkeymoto.SafeFunctionPointers.Generator
{
    internal static class Diagnostics
    {
        public static readonly DiagnosticDescriptor MMSFP1000_RequiresUnsafe = new
        (
            "MMSFP1000",
            "MMSFP1000: Function pointers require '/unsafe' compilation flag",
            "Function pointers require '/unsafe' compilation flag",
            "Usage",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        public static readonly DiagnosticDescriptor MMSFP1001_NoFileLocalTypes = new
        (
            "MMSFP1001",
            "MMSFP1001: Target type must not be a file-local type",
            "Target type '{0}' must not be declared as or contained within a file-local type",
            "Usage",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        public static readonly DiagnosticDescriptor MMSFP1002_MustBePartial = new
        (
            "MMSFP1002",
            "MMSFP1002: Target type must be 'partial'",
            "Target type '{0}' and all containing types must be declared as 'partial' types",
            "Usage",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        public static readonly DiagnosticDescriptor MMSFP1003_MustNotHaveAnyFields = new
        (
            "MMSFP1003",
            "MMSFP1003: Target type must not have any fields",
            "Target type '{0}' must not have any fields",
            "Usage",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        public static readonly DiagnosticDescriptor MMSFP1004_MustBeGenericIfNotAction = new
        (
            "MMSFP1004",
            "MMSFP1004: Target type with 'IsAction' set to 'false' must be generic",
            "Target type '{0}' with 'IsAction' set to 'false' must be generic with return type as the last type argument",
            "Usage",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        public static readonly DiagnosticDescriptor MMSFP1005_CallConvManagedMustBeSingleCallConv = new
        (
            "MMSFP1005",
            "MMSFP1005: 'CallConvManaged' is not supported with unmanaged calling conventions",
            "'CallConvManaged' is not supported with unmanaged calling conventions",
            "Usage",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        public static readonly DiagnosticDescriptor MMSFP1006_OnlyOneUnmanagedCallConv = new
        (
            "MMSFP1006",
            "MMSFP1006: Only one unmanaged calling convention is allowed",
            "Only one of 'Cdecl', 'Fastcall', 'Stdcall', 'Swift', or 'Thiscall' unmanaged calling conventions is allowed",
            "Usage",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        [Obsolete("MMSFP1007 is obsolete. Use MMSFP1008 instead.", error: true)]
        public static readonly DiagnosticDescriptor MMSFP1007_UnknownCallConv = new
        (
            "MMSFP1007",
            "MMSFP1007: Unknown calling convention will be discarded",
            "Unknown calling convention '{0}' will be discarded",
            "Usage",
            DiagnosticSeverity.Warning,
            isEnabledByDefault: false
        );

        public static readonly DiagnosticDescriptor MMSFP1008_UnknownCallConvError = new
        (
            "MMSFP1008",
            "MMSFP1008: Unknown calling convention is unsupported",
            "Unknown calling convention '{0}' is unsupported. Only calling conventions from the " +
            $"'System.Runtime.CompilerServices' namespace or '{SourceGenerator.CallConvManagedMetadataName}' are allowed," +
            " and the type name must begin with 'CallConv'.",
            "Usage",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true
        );

        /// <summary>
        /// Reports the specified diagnostics, and returns whether any of them were errors.
        /// </summary>
        /// <param name="context">The source production context used to report diagnostics.</param>
        /// <returns>
        /// <see langword="true"/> if diagnostic errors were reported; otherwise, <see langword="false"/>.
        /// </returns>
        public static bool Report(SourceProductionContext context, IEnumerable<Diagnostic> diagnostics)
        {
            bool hasErrors = false;
            foreach (var diagnostic in diagnostics)
            {
                hasErrors = hasErrors || diagnostic.Severity == DiagnosticSeverity.Error;
                context.ReportDiagnostic(diagnostic);
            }
            return hasErrors;
        }
    }
}
