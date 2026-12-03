namespace Diligent;

public partial struct MultiDrawIndexedItem
{
    [NativeTypeName("Uint32")]
    public uint NumIndices;

    [NativeTypeName("Uint32")]
    public uint FirstIndexLocation;

    [NativeTypeName("Uint32")]
    public uint BaseVertex;
}
