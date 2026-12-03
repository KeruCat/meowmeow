namespace Diligent;

public unsafe partial struct TraceRaysIndirectAttribs
{
    [NativeTypeName("const IShaderBindingTable *")]
    public IShaderBindingTable* pSBT;

    public IBuffer* pAttribsBuffer;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte AttribsBufferStateTransitionMode;

    [NativeTypeName("Uint64")]
    public ulong ArgsByteOffset;
}
