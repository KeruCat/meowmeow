namespace Diligent;

public unsafe partial struct TextureData
{
    public TextureSubResData* pSubResources;

    [NativeTypeName("Uint32")]
    public uint NumSubresources;

    [NativeTypeName("struct IDeviceContext *")]
    public IDeviceContext* pContext;
}
