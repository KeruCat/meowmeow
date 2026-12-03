namespace Diligent;

public partial struct RenderPassAttachmentDesc
{
    [NativeTypeName("TEXTURE_FORMAT")]
    public ushort Format;

    [NativeTypeName("Uint8")]
    public byte SampleCount;

    [NativeTypeName("ATTACHMENT_LOAD_OP")]
    public byte LoadOp;

    [NativeTypeName("ATTACHMENT_STORE_OP")]
    public byte StoreOp;

    [NativeTypeName("ATTACHMENT_LOAD_OP")]
    public byte StencilLoadOp;

    [NativeTypeName("ATTACHMENT_STORE_OP")]
    public byte StencilStoreOp;

    [NativeTypeName("RESOURCE_STATE")]
    public uint InitialState;

    [NativeTypeName("RESOURCE_STATE")]
    public uint FinalState;
}
