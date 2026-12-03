namespace Diligent;

public partial struct BufferProperties
{
    [NativeTypeName("Uint32")]
    public uint ConstantBufferOffsetAlignment;

    [NativeTypeName("Uint32")]
    public uint StructuredBufferOffsetAlignment;

    [NativeTypeName("Uint32")]
    public uint TextureUpdateOffsetAlignment;

    [NativeTypeName("Uint32")]
    public uint TextureUpdateStrideAlignment;
}
