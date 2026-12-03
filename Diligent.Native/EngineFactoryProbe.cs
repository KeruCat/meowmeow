namespace DiligentNet.Native;

/// <summary>
/// Stage 1 smoke test: loads a backend library, gets its engine factory and makes ONE real
/// virtual call (IEngineFactory::GetAPIInfo) to read the Diligent API version.
/// If this works, library loading, exports and the vtable layout are correct on this OS.
/// </summary>
public static unsafe class EngineFactoryProbe
{
    // Diligent interfaces are COM-like: the first field of an object is a pointer to a table of
    // function pointers. IObject occupies slots 0..3 (QueryInterface, AddRef, Release,
    // GetReferenceCounters), so IEngineFactory::GetAPIInfo is slot 4.
    // (Checked against the C headers of DiligentCore with DILIGENT_C_INTERFACE=1.)
    private const int GetApiInfoSlot = 4;

    public static IReadOnlyList<EngineBackend> AvailableBackends() =>
        OperatingSystem.IsWindows()
            ? [EngineBackend.Vulkan, EngineBackend.OpenGL, EngineBackend.D3D11, EngineBackend.D3D12]
            : [EngineBackend.Vulkan, EngineBackend.OpenGL];

    public static ProbeResult Probe(EngineBackend backend)
    {
        try
        {
            nint library = NativeLibraries.Load(backend.LibraryName());
            nint export = System.Runtime.InteropServices.NativeLibrary.GetExport(library, backend.FactoryExport());

            nint factory = ((delegate* unmanaged<nint>)export)();
            if (factory == 0)
                return new ProbeResult(backend, false, 0, "the factory function returned null");

            nint* vtable = *(nint**)factory;
            nint apiInfo = ((delegate* unmanaged<nint, nint>)vtable[GetApiInfoSlot])(factory);

            // struct APIInfo { size_t StructSize; int APIVersion; ... }
            int version = *(int*)(apiInfo + sizeof(nint));

#if HAS_BINDINGS
            // Compare the size of ~60 generated structs with what the native library reports.
            var errors = global::Diligent.AbiCheck.Verify((global::Diligent.APIInfo*)apiInfo);
            if (errors.Count > 0)
            {
                var shown = string.Join("; ", errors.Take(5));
                var more = errors.Count > 5 ? $" (+{errors.Count - 5} more)" : "";
                return new ProbeResult(backend, false, version, "ABI mismatch: " + shown + more);
            }
#endif
            return new ProbeResult(backend, true, version, null);
        }
        catch (Exception e)
        {
            return new ProbeResult(backend, false, 0, e.Message);
        }
    }
}
