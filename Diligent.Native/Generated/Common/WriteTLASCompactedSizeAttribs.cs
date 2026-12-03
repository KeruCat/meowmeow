namespace Diligent;

public unsafe partial struct WriteTLASCompactedSizeAttribs
{
    public ITopLevelAS* pTLAS;

    public IBuffer* pDestBuffer;

    [NativeTypeName("Uint64")]
    public ulong DestBufferOffset;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte TLASTransitionMode;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte BufferTransitionMode;
}
