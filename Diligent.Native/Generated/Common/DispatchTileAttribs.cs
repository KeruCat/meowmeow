namespace Diligent;

public partial struct DispatchTileAttribs
{
    [NativeTypeName("Uint32")]
    public uint ThreadsPerTileX;

    [NativeTypeName("Uint32")]
    public uint ThreadsPerTileY;

    [NativeTypeName("DRAW_FLAGS")]
    public byte Flags;
}
