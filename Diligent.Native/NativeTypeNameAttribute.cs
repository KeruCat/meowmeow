using System.Diagnostics;

namespace Diligent;

/// <summary>
/// Remembers which C type a generated member had in the Diligent headers (for example "size_t" or "Uint32").
/// ClangSharp puts this attribute on generated code but does not define it, so the project must.
/// It is only documentation: [Conditional("DEBUG")] removes it from release builds.
/// </summary>
[AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = true)]
[Conditional("DEBUG")]
internal sealed class NativeTypeNameAttribute : Attribute
{
    public NativeTypeNameAttribute(string name) => Name = name;

    public string Name { get; }
}