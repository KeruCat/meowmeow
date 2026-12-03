namespace Diligent;

public partial struct AdapterMemoryInfo
{
    [NativeTypeName("Uint64")]
    public ulong LocalMemory;

    [NativeTypeName("Uint64")]
    public ulong HostVisibleMemory;

    [NativeTypeName("Uint64")]
    public ulong UnifiedMemory;

    [NativeTypeName("Uint64")]
    public ulong MaxMemoryAllocation;

    [NativeTypeName("CPU_ACCESS_FLAGS")]
    public byte UnifiedMemoryCPUAccess;

    [NativeTypeName("BIND_FLAGS")]
    public uint MemorylessTextureBindFlags;
}
