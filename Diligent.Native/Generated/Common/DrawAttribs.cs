namespace Diligent;

public partial struct DrawAttribs
{
    [NativeTypeName("Uint32")]
    public uint NumVertices;

    [NativeTypeName("DRAW_FLAGS")]
    public byte Flags;

    [NativeTypeName("Uint32")]
    public uint NumInstances;

    [NativeTypeName("Uint32")]
    public uint StartVertexLocation;

    [NativeTypeName("Uint32")]
    public uint FirstInstanceLocation;
}
