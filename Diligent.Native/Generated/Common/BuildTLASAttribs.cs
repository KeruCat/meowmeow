namespace Diligent;

public unsafe partial struct BuildTLASAttribs
{
    public ITopLevelAS* pTLAS;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte TLASTransitionMode;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte BLASTransitionMode;

    [NativeTypeName("const TLASBuildInstanceData *")]
    public TLASBuildInstanceData* pInstances;

    [NativeTypeName("Uint32")]
    public uint InstanceCount;

    public IBuffer* pInstanceBuffer;

    [NativeTypeName("Uint64")]
    public ulong InstanceBufferOffset;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte InstanceBufferTransitionMode;

    [NativeTypeName("Uint32")]
    public uint HitGroupStride;

    [NativeTypeName("Uint32")]
    public uint BaseContributionToHitGroupIndex;

    [NativeTypeName("HIT_GROUP_BINDING_MODE")]
    public byte BindingMode;

    public IBuffer* pScratchBuffer;

    [NativeTypeName("Uint64")]
    public ulong ScratchBufferOffset;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte ScratchBufferTransitionMode;

    [NativeTypeName("bool")]
    public byte Update;
}
