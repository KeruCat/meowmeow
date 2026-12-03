namespace Diligent;

public partial struct TLASBuildInfo
{
    [NativeTypeName("Uint32")]
    public uint InstanceCount;

    [NativeTypeName("Uint32")]
    public uint HitGroupStride;

    [NativeTypeName("HIT_GROUP_BINDING_MODE")]
    public byte BindingMode;

    [NativeTypeName("Uint32")]
    public uint FirstContributionToHitGroupIndex;

    [NativeTypeName("Uint32")]
    public uint LastContributionToHitGroupIndex;
}
