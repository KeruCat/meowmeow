namespace Diligent;

public unsafe partial struct BLASTriangleDesc
{
    [NativeTypeName("const Char *")]
    public sbyte* GeometryName;

    [NativeTypeName("Uint32")]
    public uint MaxVertexCount;

    [NativeTypeName("VALUE_TYPE")]
    public byte VertexValueType;

    [NativeTypeName("Uint8")]
    public byte VertexComponentCount;

    [NativeTypeName("Uint32")]
    public uint MaxPrimitiveCount;

    [NativeTypeName("VALUE_TYPE")]
    public byte IndexType;

    [NativeTypeName("bool")]
    public byte AllowsTransforms;
}
