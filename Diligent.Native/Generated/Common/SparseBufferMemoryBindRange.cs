namespace Diligent;

public unsafe partial struct SparseBufferMemoryBindRange
{
    [NativeTypeName("Uint64")]
    public ulong BufferOffset;

    [NativeTypeName("Uint64")]
    public ulong MemoryOffset;

    [NativeTypeName("Uint64")]
    public ulong MemorySize;

    public IDeviceMemory* pMemory;
}
