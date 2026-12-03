namespace Diligent;

public unsafe partial struct CopyTextureAttribs
{
    public ITexture* pSrcTexture;

    [NativeTypeName("Uint32")]
    public uint SrcMipLevel;

    [NativeTypeName("Uint32")]
    public uint SrcSlice;

    [NativeTypeName("const Box *")]
    public Box* pSrcBox;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte SrcTextureTransitionMode;

    public ITexture* pDstTexture;

    [NativeTypeName("Uint32")]
    public uint DstMipLevel;

    [NativeTypeName("Uint32")]
    public uint DstSlice;

    [NativeTypeName("Uint32")]
    public uint DstX;

    [NativeTypeName("Uint32")]
    public uint DstY;

    [NativeTypeName("Uint32")]
    public uint DstZ;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte DstTextureTransitionMode;
}
