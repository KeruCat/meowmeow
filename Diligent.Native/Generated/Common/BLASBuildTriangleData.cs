namespace Diligent;

public unsafe partial struct BLASBuildTriangleData
{
    [NativeTypeName("const Char *")]
    public sbyte* GeometryName;

    public IBuffer* pVertexBuffer;

    [NativeTypeName("Uint64")]
    public ulong VertexOffset;

    [NativeTypeName("Uint32")]
    public uint VertexStride;

    [NativeTypeName("Uint32")]
    public uint VertexCount;

    [NativeTypeName("VALUE_TYPE")]
    public byte VertexValueType;

    [NativeTypeName("Uint8")]
    public byte VertexComponentCount;

    [NativeTypeName("Uint32")]
    public uint PrimitiveCount;

    public IBuffer* pIndexBuffer;

    [NativeTypeName("Uint64")]
    public ulong IndexOffset;

    [NativeTypeName("VALUE_TYPE")]
    public byte IndexType;

    public IBuffer* pTransformBuffer;

    [NativeTypeName("Uint64")]
    public ulong TransformBufferOffset;

    [NativeTypeName("RAYTRACING_GEOMETRY_FLAGS")]
    public byte Flags;
}
