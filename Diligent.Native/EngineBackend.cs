namespace DiligentNet.Native;

public enum EngineBackend
{
    Vulkan,
    OpenGL,   // OpenGL on desktop, OpenGL ES on Android
    D3D11,    // Windows only
    D3D12,    // Windows only
}

internal static class EngineBackendNames
{
    /// <summary>Base name of the native library (the CMake OUTPUT_NAME of the Diligent target).</summary>
    public static string LibraryName(this EngineBackend backend) => backend switch
    {
        EngineBackend.Vulkan => "GraphicsEngineVk",
        EngineBackend.OpenGL => "GraphicsEngineOpenGL",
        EngineBackend.D3D11  => "GraphicsEngineD3D11",
        EngineBackend.D3D12  => "GraphicsEngineD3D12",
        _ => throw new ArgumentOutOfRangeException(nameof(backend)),
    };

    /// <summary>
    /// Exported C function that returns the engine factory.
    /// On Windows, Diligent exports functions without the "Diligent_" prefix,
    /// whereas on Unix/Linux/Android they are exported with the "Diligent_" prefix.
    /// </summary>
    public static string FactoryExport(this EngineBackend backend)
    {
        string baseName = backend switch
        {
            EngineBackend.Vulkan => "GetEngineFactoryVk",
            EngineBackend.OpenGL => "GetEngineFactoryOpenGL",
            EngineBackend.D3D11  => "GetEngineFactoryD3D11",
            EngineBackend.D3D12  => "GetEngineFactoryD3D12",
            _ => throw new ArgumentOutOfRangeException(nameof(backend)),
        };

        return OperatingSystem.IsWindows() ? baseName : $"Diligent_{baseName}";
    }
}
