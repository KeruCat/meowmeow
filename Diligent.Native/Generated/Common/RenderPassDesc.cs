namespace Diligent;

public unsafe partial struct RenderPassDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("Uint32")]
    public uint AttachmentCount;

    [NativeTypeName("const RenderPassAttachmentDesc *")]
    public RenderPassAttachmentDesc* pAttachments;

    [NativeTypeName("Uint32")]
    public uint SubpassCount;

    [NativeTypeName("const SubpassDesc *")]
    public SubpassDesc* pSubpasses;

    [NativeTypeName("Uint32")]
    public uint DependencyCount;

    [NativeTypeName("const SubpassDependencyDesc *")]
    public SubpassDependencyDesc* pDependencies;
}
