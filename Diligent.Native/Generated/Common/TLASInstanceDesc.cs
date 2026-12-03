namespace Diligent;

public unsafe partial struct TLASInstanceDesc
{
    [NativeTypeName("Uint32")]
    public uint ContributionToHitGroupIndex;

    [NativeTypeName("Uint32")]
    public uint InstanceIndex;

    public IBottomLevelAS* pBLAS;
}
