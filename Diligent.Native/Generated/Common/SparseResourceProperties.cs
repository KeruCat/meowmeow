namespace Diligent;

public partial struct SparseResourceProperties
{
    [NativeTypeName("Uint64")]
    public ulong AddressSpaceSize;

    [NativeTypeName("Uint64")]
    public ulong ResourceSpaceSize;

    [NativeTypeName("SPARSE_RESOURCE_CAP_FLAGS")]
    public uint CapFlags;

    [NativeTypeName("Uint32")]
    public uint StandardBlockSize;

    [NativeTypeName("BIND_FLAGS")]
    public uint BufferBindFlags;

    [NativeTypeName("Uint32")]
    public uint _Padding;
}
