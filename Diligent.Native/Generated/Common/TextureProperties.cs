namespace Diligent;

public partial struct TextureProperties
{
    [NativeTypeName("Uint32")]
    public uint MaxTexture1DDimension;

    [NativeTypeName("Uint32")]
    public uint MaxTexture1DArraySlices;

    [NativeTypeName("Uint32")]
    public uint MaxTexture2DDimension;

    [NativeTypeName("Uint32")]
    public uint MaxTexture2DArraySlices;

    [NativeTypeName("Uint32")]
    public uint MaxTexture3DDimension;

    [NativeTypeName("Uint32")]
    public uint MaxTextureCubeDimension;

    [NativeTypeName("bool")]
    public byte Texture2DMSSupported;

    [NativeTypeName("bool")]
    public byte Texture2DMSArraySupported;

    [NativeTypeName("bool")]
    public byte TextureViewSupported;

    [NativeTypeName("bool")]
    public byte CubemapArraysSupported;

    [NativeTypeName("bool")]
    public byte TextureView2DOn3DSupported;
}
