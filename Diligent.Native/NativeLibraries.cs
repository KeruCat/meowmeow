using System.Runtime.InteropServices;

namespace DiligentNet.Native;

/// <summary>Finds and loads the native Diligent libraries on Windows, Linux and Android.</summary>
public static class NativeLibraries
{
    /// <param name="baseName">For example "GraphicsEngineVk".</param>
    public static nint Load(string baseName)
    {
        var tried = new List<string>();
        foreach (var fileName in Candidates(baseName))
        {
            tried.Add(fileName);
            // Default probing: the folder of this assembly first, then the OS search path
            // (on Android: the native library folder of the app).
            if (NativeLibrary.TryLoad(fileName, typeof(NativeLibraries).Assembly, null, out var handle))
                return handle;
        }
        throw new DllNotFoundException($"Could not load '{baseName}'. Tried: {string.Join(", ", tried)}");
    }

    private static IEnumerable<string> Candidates(string baseName)
    {
        if (OperatingSystem.IsWindows())
        {
            // Diligent names its DLLs GraphicsEngineVk_64r.dll (r = release, d = debug)
            var bits = Environment.Is64BitProcess ? "64" : "32";
            yield return $"{baseName}_{bits}r.dll";
            yield return $"{baseName}_{bits}d.dll";
            yield return $"{baseName}.dll";          // libraries that are not Diligent's own (DiligentNetDefaults)
        }
        else
        {
            // Linux and Android
            yield return $"lib{baseName}.so";
        }
    }
}
