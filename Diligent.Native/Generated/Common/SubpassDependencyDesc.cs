namespace Diligent;

public partial struct SubpassDependencyDesc
{
    [NativeTypeName("Uint32")]
    public uint SrcSubpass;

    [NativeTypeName("Uint32")]
    public uint DstSubpass;

    [NativeTypeName("PIPELINE_STAGE_FLAGS")]
    public uint SrcStageMask;

    [NativeTypeName("PIPELINE_STAGE_FLAGS")]
    public uint DstStageMask;

    [NativeTypeName("ACCESS_FLAGS")]
    public uint SrcAccessMask;

    [NativeTypeName("ACCESS_FLAGS")]
    public uint DstAccessMask;
}
