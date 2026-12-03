namespace Diligent;

public unsafe partial struct SparseTextureMemoryBindRange
{
    [NativeTypeName("Uint32")]
    public uint MipLevel;

    [NativeTypeName("Uint32")]
    public uint ArraySlice;

    public Box Region;

    [NativeTypeName("Uint64")]
    public ulong OffsetInMipTail;

    [NativeTypeName("Uint64")]
    public ulong MemorySize;

    [NativeTypeName("Uint64")]
    public ulong MemoryOffset;

    public IDeviceMemory* pMemory;
}
