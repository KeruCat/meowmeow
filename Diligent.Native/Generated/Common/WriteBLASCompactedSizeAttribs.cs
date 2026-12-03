namespace Diligent;

public unsafe partial struct WriteBLASCompactedSizeAttribs
{
    public IBottomLevelAS* pBLAS;

    public IBuffer* pDestBuffer;

    [NativeTypeName("Uint64")]
    public ulong DestBufferOffset;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte BLASTransitionMode;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte BufferTransitionMode;
}
