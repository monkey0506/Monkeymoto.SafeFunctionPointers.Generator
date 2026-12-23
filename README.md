# Monkeymoto.SafeFunctionPointers.Generator
**Monkeymoto.SafeFunctionPointers.Generator**

C# incremental generator to generate "*safe*" function pointer wrappers around [unsafe function
pointers](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/unsafe-code#2433-function-pointers).

### "Safe" function pointers

This generator does not control how function pointers are used by you or any sources that you
pass the pointer to. "*Safe*" in this context only refers to the `/unsafe` compiler switch,
which is not required by those consuming a wrapped pointer.

Any projects using this generator **will** need `/unsafe` code compilation, as the generated
source files use bare function pointers (`delegate*`s).

### Implementing a wrapper

To implement a wrapper around a function pointer, you just need the type declaration and the
[SafeFunctionPointer](SafeFunctionPointerAttribute.cs) attribute, which requires `CallConvs` and
`IsAction` to be specified.

```C#
[SafeFunctionPointer(CallConvs = [typeof(CallConvCdecl)], IsAction = true)]
public readonly partial struct UnmanagedCdeclActionPtr { }

[SafeFunctionPointer(CallConvs = [typeof(CallConvCdecl)], IsAction = true)]
public readonly partial struct UnmanagedCdeclActionPtr<T> { }
```

Your type bearing the `SafeFunctionPointer` attribute **must** be declared as `partial` and must
**not** be declared as a `file`-local type or contained inside of a file-local type. If your
type is nested, every containing type must also be declared as `partial`.

Your type must **not** have any fields, and must not have any properties or methods that collide
with those that are generated.

#### CallConvs

The `CallConvs` property mirrors the [UnmanagedCallersOnly](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.unmanagedcallersonlyattribute)
attribute. This is an array of `Type`s that represent calling conventions. In addition to the
built-in calling convention classes from the `System.Runtime.CompilerServices` namespace,
[CallConvManaged](CallConvManaged.cs) is provided to specify the `managed` calling convention
(`delgate* managed`) and disambiguate it from the bare `unmanaged` calling convention.

`CallConvManaged` is not compatible with any other calling convention.

#### IsAction

The `IsAction` property controls how generic type arguments on your type are interpreted.

*If `IsAction` is set to `false`, then your type **must** be generic, and the last generic type
argument will be used as the return type of your function pointer.* Otherwise, the return type
of your function pointer will be `void`.

### Generated implementation

Once the `SafeFunctionPointer` attribute is applied (and your project links to this source
generator), the following source elements will be generated. For the sake of this example, we
will assume the definition of `UnmanagedCdeclActionPtr<T>` shown above.

* *Constructor:* `UnmanagedCdeclActionPtr(delegate* unmanaged[Cdecl]<T, void> ptr)`
* *Field:* `private delegate* unmanaged[Cdecl]<T, void> ptr = ptr;`
* *Property:* `public bool IsNull { get; }`
	* Returns whether the function pointer is `null`.
* *Function:* `public static UnmanagedCdeclActionPtr<T> GetFunctionPointer(MethodInfo methodInfo)`
	* Gets a safe function pointer from a managed method that is marked with the
	  `UnmanagedCallersOnly` attribute. The method must be static and have an unmanaged calling
	  convention that exactly matches the safe function pointer (e.g., `Cdecl`).
* *Function:* `public static UnmanagedCdeclActionPtr<T> GetFunctionPointer(Type type, string
  methodName, BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public)`
    * Gets a safe function pointer from a managed method that is marked with the
	  `UnmanagedCallersOnly` attribute. The method must be static and have an unmanaged calling
	  convention that exactly matches the safe function pointer (e.g., `Cdecl`).
* *Conversion operators:*
    * `implicit delegate* unmanaged[Cdecl]<T, void>(UnmanagedCdeclActionPtr<T>)` *requires
	  `/unsafe`*
	* `implicit UnmanagedCdeclActionPtr<T>(delegate* unmanaged[Cdecl]<T, void>)` *requires
	  `/unsafe`*
	* `implicit void*(UnmanagedCdeclActionPtr<T>)` *requires `/unsafe`*
	* `explicit UnmanagedCdeclActionPtr<T>(void*)` *requires `/unsafe`*
	* `explicit nint(UnmanagedCdeclActionPtr<T>)`
	* `explicit UnmanagedCdeclActionPtr<T>(nint)`
* *Equality operators and IEquatable:*
    * `bool operator ==(UnmanagedCdeclActionPtr<T>, UnmanagedCdeclActionPtr<T>)`
	* `bool operator ==(UnmanagedCdeclActionPtr<T>, nint)`
	* `bool operator ==(nint left, UnmanagedCdeclActionPtr<T>)`
	* `bool Equals(UnmanagedCdeclActionPtr<T>)`
	* `bool Equals(nint)`
	* *Note:* Equality comparisons between function pointers may have unexpected results, as
	  taking the address of a managed function with the address-of (&) operator may yield
	  different addresses. Use these functions at your own discretion.
* *Function:* `public void Invoke(T)`
    * Invokes the function pointed to by this function pointer. **Results of this function are
	  the same as directly invoking the function pointer. Use at your own risk.**
* *Extension function:* `public static void
  ArgumentNullException.ThrowIfNull<T>(UnmanagedCdeclActionPtr<T>, string?)`
    * *Requires .NET 10+* Throws an `ArgumentNullException` if the specified safe pointer wraps
	  a `null` function pointer.
    * *Note:* Calling this extension method requires explicitly specifying the type arguments.

Where possible, implementations should be inlined to remove any overhead of the wrapper. Raw
performance is not guaranteed to match invoking the raw function pointer directly.

### Use from a "safe" assembly

Using this source generator requires the `/unsafe` compiler switch. After you have generated
safe function pointer wrappers, other assemblies without the `/unsafe` switch can reference your
assembly, and use those types without an `unsafe` context. A simple example program, compiled
*without* the `/unsafe` switch, demonstrates using safe function pointers *without* an `unsafe`
context:

```C#
[UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
private static void UnmanagedPrint(nint pStr)
{
    Console.WriteLine(Marshal.PtrToStringUTF8(pStr));
}

private static void InvokePointer(UnmanagedCdeclActionPtr<nint> pFunc, nint value)
{
    // we have to specify type arguments or the compiler will prefer the object? and void*
    // functions, and report that this call is ambiguous; this invokes an extension with the
    // safe function pointer instead
    ArgumentNullException.ThrowIfNull<nint>(pFunc);
    pFunc.Invoke(value);
}

private static void Print(string str)
{
    ArgumentNullException.ThrowIfNull(str);
    // get a safe function pointer to a managed function marked with `UnmanagedCallersOnly`
    // this call will throw an exception if the method is not `UnmanagedCallersOnly`
    var pFunc = UnmanagedCdeclActionPtr<nint>.GetFunctionPointer
    (
        typeof(Program),
        nameof(UnmanagedPrint),
        BindingFlags.NonPublic | BindingFlags.Static
    );
    if (pFunc.IsNull)
    {
        // we know that our function pointer will not be null; just a demo of the property
        throw new UnreachableException();
    }
    nint pStr = Marshal.StringToCoTaskMemUTF8(str);
    // use another method to demo the `ArgumentNullException` extension
    InvokePointer(pFunc, pStr);
    Marshal.FreeCoTaskMem(pStr);
}

private static void Main()
{
    Print("Hello World!");
}
```
