namespace Diligent;

public unsafe partial struct FramebufferDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    public IRenderPass* pRenderPass;

    [NativeTypeName("Uint32")]
    public uint AttachmentCount;

    [NativeTypeName("ITextureView *const *")]
    public ITextureView** ppAttachments;

    [NativeTypeName("Uint32")]
    public uint Width;

    [NativeTypeName("Uint32")]
    public uint Height;

    [NativeTypeName("Uint32")]
    public uint NumArraySlices;
}
