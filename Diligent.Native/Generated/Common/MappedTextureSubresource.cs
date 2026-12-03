namespace Diligent;

public unsafe partial struct MappedTextureSubresource
{
    [NativeTypeName("PVoid")]
    public void* pData;

    [NativeTypeName("Uint64")]
    public ulong Stride;

    [NativeTypeName("Uint64")]
    public ulong DepthStride;
}
