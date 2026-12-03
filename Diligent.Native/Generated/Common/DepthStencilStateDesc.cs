namespace Diligent;

public partial struct DepthStencilStateDesc
{
    [NativeTypeName("bool")]
    public byte DepthEnable;

    [NativeTypeName("bool")]
    public byte DepthWriteEnable;

    [NativeTypeName("COMPARISON_FUNCTION")]
    public byte DepthFunc;

    [NativeTypeName("bool")]
    public byte StencilEnable;

    [NativeTypeName("Uint8")]
    public byte StencilReadMask;

    [NativeTypeName("Uint8")]
    public byte StencilWriteMask;

    public StencilOpDesc FrontFace;

    public StencilOpDesc BackFace;
}
