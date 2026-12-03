namespace Diligent;

public unsafe partial struct BottomLevelASDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("const BLASTriangleDesc *")]
    public BLASTriangleDesc* pTriangles;

    [NativeTypeName("Uint32")]
    public uint TriangleCount;

    [NativeTypeName("const BLASBoundingBoxDesc *")]
    public BLASBoundingBoxDesc* pBoxes;

    [NativeTypeName("Uint32")]
    public uint BoxCount;

    [NativeTypeName("RAYTRACING_BUILD_AS_FLAGS")]
    public byte Flags;

    [NativeTypeName("Uint64")]
    public ulong CompactedSize;

    [NativeTypeName("Uint64")]
    public ulong ImmediateContextMask;
}
