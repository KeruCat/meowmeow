namespace Diligent;

public partial struct DepthStencilClearValue
{
    [NativeTypeName("Float32")]
    public float Depth;

    [NativeTypeName("Uint8")]
    public byte Stencil;
}
