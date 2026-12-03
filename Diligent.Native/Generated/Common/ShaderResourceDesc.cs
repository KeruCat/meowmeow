namespace Diligent;

public unsafe partial struct ShaderResourceDesc
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("SHADER_RESOURCE_TYPE")]
    public byte Type;

    [NativeTypeName("Uint32")]
    public uint ArraySize;
}
