namespace Diligent;

public unsafe partial struct BuildBLASAttribs
{
    public IBottomLevelAS* pBLAS;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte BLASTransitionMode;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte GeometryTransitionMode;

    [NativeTypeName("const BLASBuildTriangleData *")]
    public BLASBuildTriangleData* pTriangleData;

    [NativeTypeName("Uint32")]
    public uint TriangleDataCount;

    [NativeTypeName("const BLASBuildBoundingBoxData *")]
    public BLASBuildBoundingBoxData* pBoxData;

    [NativeTypeName("Uint32")]
    public uint BoxDataCount;

    public IBuffer* pScratchBuffer;

    [NativeTypeName("Uint64")]
    public ulong ScratchBufferOffset;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte ScratchBufferTransitionMode;

    [NativeTypeName("bool")]
    public byte Update;
}
