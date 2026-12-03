namespace Diligent;

public unsafe partial struct SubpassDesc
{
    [NativeTypeName("Uint32")]
    public uint InputAttachmentCount;

    [NativeTypeName("const AttachmentReference *")]
    public AttachmentReference* pInputAttachments;

    [NativeTypeName("Uint32")]
    public uint RenderTargetAttachmentCount;

    [NativeTypeName("const AttachmentReference *")]
    public AttachmentReference* pRenderTargetAttachments;

    [NativeTypeName("const AttachmentReference *")]
    public AttachmentReference* pResolveAttachments;

    [NativeTypeName("const AttachmentReference *")]
    public AttachmentReference* pDepthStencilAttachment;

    [NativeTypeName("Uint32")]
    public uint PreserveAttachmentCount;

    [NativeTypeName("const Uint32 *")]
    public uint* pPreserveAttachments;

    [NativeTypeName("const ShadingRateAttachment *")]
    public ShadingRateAttachment* pShadingRateAttachment;
}
