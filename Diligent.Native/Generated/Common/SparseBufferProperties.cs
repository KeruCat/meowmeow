namespace Diligent;

public partial struct SparseBufferProperties
{
    [NativeTypeName("Uint64")]
    public ulong AddressSpaceSize;

    [NativeTypeName("Uint32")]
    public uint BlockSize;
}
