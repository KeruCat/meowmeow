using System.Runtime.InteropServices;

namespace DiligentNet.Native;

/// <summary>
/// Gives Diligent structs the default values they have in C++.
/// In C++ many structs declare defaults (EngineCreateInfo.EngineAPIVersion, buffer sizes, ...), but a C#
/// struct starts out all zeros, which is often invalid. The values come from the native library
/// DiligentNetDefaults, which constructs the struct the C++ way (see tools/BindingGen).
/// </summary>
/// <example><c>var info = Defaults.Of&lt;EngineVkCreateInfo&gt;();</c></example>
public static unsafe class Defaults
{
    public static T Of<T>() where T : unmanaged => DefaultsOf<T>.Create();

    private static class DefaultsOf<T> where T : unmanaged
    {
        private static delegate* unmanaged<void*, nuint, int> s_fill;

        public static T Create()
        {
            var fill = s_fill;
            if (fill == null)
                s_fill = fill = Resolve();

            T value = default;
            if (fill(&value, (nuint)sizeof(T)) == 0)
                throw new InvalidOperationException(
                    $"{typeof(T).Name}: the C# struct has a different size than the native one " +
                    "(the bindings were generated for another Diligent version than the native libraries).");
            return value;
        }

        private static delegate* unmanaged<void*, nuint, int> Resolve()
        {
            var export = "DN_Default_" + typeof(T).Name;
            nint library = NativeLibraries.Load("DiligentNetDefaults");
            if (!NativeLibrary.TryGetExport(library, export, out nint address))
                throw new InvalidOperationException(
                    $"{typeof(T).Name} has no default values: DiligentNetDefaults does not export '{export}'. " +
                    "Run tools/BindingGen and rebuild the native libraries.");
            return (delegate* unmanaged<void*, nuint, int>)address;
        }
    }
}
