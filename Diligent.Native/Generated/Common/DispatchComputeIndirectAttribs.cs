namespace Diligent;

public unsafe partial struct DispatchComputeIndirectAttribs
{
    public IBuffer* pAttribsBuffer;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte AttribsBufferStateTransitionMode;

    [NativeTypeName("Uint64")]
    public ulong DispatchArgsByteOffset;

    [NativeTypeName("Uint32")]
    public uint MtlThreadGroupSizeX;

    [NativeTypeName("Uint32")]
    public uint MtlThreadGroupSizeY;

    [NativeTypeName("Uint32")]
    public uint MtlThreadGroupSizeZ;
}
