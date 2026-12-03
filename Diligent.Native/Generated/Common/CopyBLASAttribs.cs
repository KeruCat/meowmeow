namespace Diligent;

public unsafe partial struct CopyBLASAttribs
{
    public IBottomLevelAS* pSrc;

    public IBottomLevelAS* pDst;

    [NativeTypeName("COPY_AS_MODE")]
    public byte Mode;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte SrcTransitionMode;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte DstTransitionMode;
}
