namespace Diligent;

public unsafe partial struct MultiDrawIndexedAttribs
{
    [NativeTypeName("Uint32")]
    public uint DrawCount;

    [NativeTypeName("const MultiDrawIndexedItem *")]
    public MultiDrawIndexedItem* pDrawItems;

    [NativeTypeName("VALUE_TYPE")]
    public byte IndexType;

    [NativeTypeName("DRAW_FLAGS")]
    public byte Flags;

    [NativeTypeName("Uint32")]
    public uint NumInstances;

    [NativeTypeName("Uint32")]
    public uint FirstInstanceLocation;
}
