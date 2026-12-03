namespace Diligent;

public unsafe partial struct MultiDrawAttribs
{
    [NativeTypeName("Uint32")]
    public uint DrawCount;

    [NativeTypeName("const MultiDrawItem *")]
    public MultiDrawItem* pDrawItems;

    [NativeTypeName("DRAW_FLAGS")]
    public byte Flags;

    [NativeTypeName("Uint32")]
    public uint NumInstances;

    [NativeTypeName("Uint32")]
    public uint FirstInstanceLocation;
}
