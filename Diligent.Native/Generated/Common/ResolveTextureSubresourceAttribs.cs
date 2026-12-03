namespace Diligent;

public partial struct ResolveTextureSubresourceAttribs
{
    [NativeTypeName("Uint32")]
    public uint SrcMipLevel;

    [NativeTypeName("Uint32")]
    public uint SrcSlice;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte SrcTextureTransitionMode;

    [NativeTypeName("Uint32")]
    public uint DstMipLevel;

    [NativeTypeName("Uint32")]
    public uint DstSlice;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte DstTextureTransitionMode;

    [NativeTypeName("TEXTURE_FORMAT")]
    public ushort Format;
}
