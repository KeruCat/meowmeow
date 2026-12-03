namespace Diligent;

public partial struct RenderTargetBlendDesc
{
    [NativeTypeName("bool")]
    public byte BlendEnable;

    [NativeTypeName("bool")]
    public byte LogicOperationEnable;

    [NativeTypeName("BLEND_FACTOR")]
    public sbyte SrcBlend;

    [NativeTypeName("BLEND_FACTOR")]
    public sbyte DestBlend;

    [NativeTypeName("BLEND_OPERATION")]
    public sbyte BlendOp;

    [NativeTypeName("BLEND_FACTOR")]
    public sbyte SrcBlendAlpha;

    [NativeTypeName("BLEND_FACTOR")]
    public sbyte DestBlendAlpha;

    [NativeTypeName("BLEND_OPERATION")]
    public sbyte BlendOpAlpha;

    [NativeTypeName("LOGIC_OPERATION")]
    public sbyte LogicOp;

    [NativeTypeName("COLOR_MASK")]
    public byte RenderTargetWriteMask;
}
