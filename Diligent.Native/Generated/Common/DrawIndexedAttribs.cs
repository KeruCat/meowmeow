namespace Diligent;

public partial struct DrawIndexedAttribs
{
    [NativeTypeName("Uint32")]
    public uint NumIndices;

    [NativeTypeName("VALUE_TYPE")]
    public byte IndexType;

    [NativeTypeName("DRAW_FLAGS")]
    public byte Flags;

    [NativeTypeName("Uint32")]
    public uint NumInstances;

    [NativeTypeName("Uint32")]
    public uint FirstIndexLocation;

    [NativeTypeName("Uint32")]
    public uint BaseVertex;

    [NativeTypeName("Uint32")]
    public uint FirstInstanceLocation;
}
