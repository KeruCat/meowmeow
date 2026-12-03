namespace Diligent;

public partial struct RasterizerStateDesc
{
    [NativeTypeName("FILL_MODE")]
    public sbyte FillMode;

    [NativeTypeName("CULL_MODE")]
    public sbyte CullMode;

    [NativeTypeName("bool")]
    public byte FrontCounterClockwise;

    [NativeTypeName("bool")]
    public byte DepthClipEnable;

    [NativeTypeName("bool")]
    public byte ScissorEnable;

    [NativeTypeName("bool")]
    public byte AntialiasedLineEnable;

    [NativeTypeName("Int32")]
    public int DepthBias;

    [NativeTypeName("Float32")]
    public float DepthBiasClamp;

    [NativeTypeName("Float32")]
    public float SlopeScaledDepthBias;
}
