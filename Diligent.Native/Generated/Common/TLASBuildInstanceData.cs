namespace Diligent;

public unsafe partial struct TLASBuildInstanceData
{
    [NativeTypeName("const Char *")]
    public sbyte* InstanceName;

    public IBottomLevelAS* pBLAS;

    public InstanceMatrix Transform;

    [NativeTypeName("Uint32")]
    public uint CustomId;

    [NativeTypeName("RAYTRACING_INSTANCE_FLAGS")]
    public byte Flags;

    [NativeTypeName("Uint8")]
    public byte Mask;

    [NativeTypeName("Uint32")]
    public uint ContributionToHitGroupIndex;
}
