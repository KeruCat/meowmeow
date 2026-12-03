namespace Diligent;

public partial struct DrawCommandProperties
{
    [NativeTypeName("DRAW_COMMAND_CAP_FLAGS")]
    public ushort CapFlags;

    [NativeTypeName("Uint32")]
    public uint MaxIndexValue;

    [NativeTypeName("Uint32")]
    public uint MaxDrawIndirectCount;
}
