namespace Diligent;

public unsafe partial struct StateTransitionDesc
{
    public IDeviceObject* pResourceBefore;

    public IDeviceObject* pResource;

    [NativeTypeName("Uint32")]
    public uint FirstMipLevel;

    [NativeTypeName("Uint32")]
    public uint MipLevelsCount;

    [NativeTypeName("Uint32")]
    public uint FirstArraySlice;

    [NativeTypeName("Uint32")]
    public uint ArraySliceCount;

    [NativeTypeName("RESOURCE_STATE")]
    public uint OldState;

    [NativeTypeName("RESOURCE_STATE")]
    public uint NewState;

    [NativeTypeName("STATE_TRANSITION_TYPE")]
    public byte TransitionType;

    [NativeTypeName("STATE_TRANSITION_FLAGS")]
    public byte Flags;
}
