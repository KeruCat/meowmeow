namespace Diligent;

public unsafe partial struct TextureSubResData
{
    [NativeTypeName("const void *")]
    public void* pData;

    [NativeTypeName("struct IBuffer *")]
    public IBuffer* pSrcBuffer;

    [NativeTypeName("Uint64")]
    public ulong SrcOffset;

    [NativeTypeName("Uint64")]
    public ulong Stride;

    [NativeTypeName("Uint64")]
    public ulong DepthStride;
}
