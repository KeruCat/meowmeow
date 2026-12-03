namespace Diligent;

public partial struct WebGPUResourceAttribs
{
    [NativeTypeName("WEB_GPU_BINDING_TYPE")]
    public byte BindingType;

    [NativeTypeName("RESOURCE_DIMENSION")]
    public byte TextureViewDim;

    [NativeTypeName("TEXTURE_FORMAT")]
    public ushort UAVTextureFormat;
}
