namespace Diligent;

public partial struct StencilOpDesc
{
    [NativeTypeName("STENCIL_OP")]
    public sbyte StencilFailOp;

    [NativeTypeName("STENCIL_OP")]
    public sbyte StencilDepthFailOp;

    [NativeTypeName("STENCIL_OP")]
    public sbyte StencilPassOp;

    [NativeTypeName("COMPARISON_FUNCTION")]
    public byte StencilFunc;
}
