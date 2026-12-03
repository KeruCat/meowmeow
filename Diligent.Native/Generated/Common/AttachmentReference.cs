namespace Diligent;

public partial struct AttachmentReference
{
    [NativeTypeName("Uint32")]
    public uint AttachmentIndex;

    [NativeTypeName("RESOURCE_STATE")]
    public uint State;
}
