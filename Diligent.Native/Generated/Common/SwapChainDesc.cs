namespace Diligent;

public partial struct SwapChainDesc
{
    [NativeTypeName("Uint32")]
    public uint Width;

    [NativeTypeName("Uint32")]
    public uint Height;

    [NativeTypeName("TEXTURE_FORMAT")]
    public ushort ColorBufferFormat;

    [NativeTypeName("TEXTURE_FORMAT")]
    public ushort DepthBufferFormat;

    [NativeTypeName("SWAP_CHAIN_USAGE_FLAGS")]
    public uint Usage;

    [NativeTypeName("SURFACE_TRANSFORM")]
    public uint PreTransform;

    [NativeTypeName("Uint32")]
    public uint BufferCount;

    [NativeTypeName("Float32")]
    public float DefaultDepthValue;

    [NativeTypeName("Uint8")]
    public byte DefaultStencilValue;

    [NativeTypeName("bool")]
    public byte IsPrimary;
}
