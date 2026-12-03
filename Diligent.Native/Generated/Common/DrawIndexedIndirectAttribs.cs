namespace Diligent;

public unsafe partial struct DrawIndexedIndirectAttribs
{
    [NativeTypeName("VALUE_TYPE")]
    public byte IndexType;

    public IBuffer* pAttribsBuffer;

    [NativeTypeName("Uint64")]
    public ulong DrawArgsOffset;

    [NativeTypeName("DRAW_FLAGS")]
    public byte Flags;

    [NativeTypeName("Uint32")]
    public uint DrawCount;

    [NativeTypeName("Uint32")]
    public uint DrawArgsStride;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte AttribsBufferStateTransitionMode;

    public IBuffer* pCounterBuffer;

    [NativeTypeName("Uint64")]
    public ulong CounterOffset;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte CounterBufferStateTransitionMode;
}
