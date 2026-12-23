; Shipped analyzer releases ; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

## Release 1.0.0

### New Rules

Rule ID   | Category | Severity | Notes
----------|----------|----------|--------------------
MMSFP1000 | Usage    | Error    | MMSFP1000_RequiresUnsafe, [Documentation](https://github.com/monkey0506/Monkeymoto.SafeFunctionPointers.Generator/wiki/Diagnostics#MMSFP1000_RequiresUnsafe)
MMSFP1001 | Usage    | Error    | MMSFP1001_NoFileLocalTypes, [Documentation](https://github.com/monkey0506/Monkeymoto.SafeFunctionPointers.Generator/wiki/Diagnostics#MMSFP1001_NoFileLocalTypes)
MMSFP1002 | Usage    | Error    | MMSFP1002_MustBePartial, [Documentation](https://github.com/monkey0506/Monkeymoto.SafeFunctionPointers.Generator/wiki/Diagnostics#MMSFP1002_MustBePartial)
MMSFP1003 | Usage    | Error    | MMSFP1003_MustNotHaveAnyFields, [Documentation](https://github.com/monkey0506/Monkeymoto.SafeFunctionPointers.Generator/wiki/Diagnostics#MMSFP1003_MustNotHaveAnyFields)
MMSFP1004 | Usage    | Error    | MMSFP1004_MustBeGenericIfNotAction, [Documentation](https://github.com/monkey0506/Monkeymoto.SafeFunctionPointers.Generator/wiki/Diagnostics#MMSFP1004_MustBeGenericIfNotAction)
MMSFP1005 | Usage    | Error    | MMSFP1005_CallConvManagedMustBeSingleCallConv, [Documentation](https://github.com/monkey0506/Monkeymoto.SafeFunctionPointers.Generator/wiki/Diagnostics#MMSFP1005_CallConvManagedMustBeSingleCallConv)
MMSFP1006 | Usage    | Error    | MMSFP1006_OnlyOneUnmanagedCallConv, [Documentation](https://github.com/monkey0506/Monkeymoto.SafeFunctionPointers.Generator/wiki/Diagnostics#MMSFP1006_OnlyOneUnmanagedCallConv)
MMSFP1007 | Usage    | Warning  | MMSFP1007_UnknownCallConv, [Documentation](https://github.com/monkey0506/Monkeymoto.SafeFunctionPointers.Generator/wiki/Diagnostics#MMSFP1007_UnknownCallConv)
