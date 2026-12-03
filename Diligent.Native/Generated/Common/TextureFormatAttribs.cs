namespace Diligent;

public unsafe partial struct TextureFormatAttribs
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("TEXTURE_FORMAT")]
    public ushort Format;

    [NativeTypeName("Uint8")]
    public byte ComponentSize;

    [NativeTypeName("Uint8")]
    public byte NumComponents;

    [NativeTypeName("COMPONENT_TYPE")]
    public byte ComponentType;

    [NativeTypeName("bool")]
    public byte IsTypeless;

    [NativeTypeName("Uint8")]
    public byte BlockWidth;

    [NativeTypeName("Uint8")]
    public byte BlockHeight;
}
