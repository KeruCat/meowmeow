namespace Diligent;

public unsafe partial struct UpdateIndirectRTBufferAttribs
{
    public IBuffer* pAttribsBuffer;

    [NativeTypeName("Uint64")]
    public ulong AttribsBufferOffset;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte TransitionMode;
}
