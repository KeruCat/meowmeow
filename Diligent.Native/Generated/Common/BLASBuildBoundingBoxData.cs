namespace Diligent;

public unsafe partial struct BLASBuildBoundingBoxData
{
    [NativeTypeName("const Char *")]
    public sbyte* GeometryName;

    public IBuffer* pBoxBuffer;

    [NativeTypeName("Uint64")]
    public ulong BoxOffset;

    [NativeTypeName("Uint32")]
    public uint BoxStride;

    [NativeTypeName("Uint32")]
    public uint BoxCount;

    [NativeTypeName("RAYTRACING_GEOMETRY_FLAGS")]
    public byte Flags;
}
