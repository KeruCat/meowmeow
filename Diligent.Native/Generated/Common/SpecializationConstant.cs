namespace Diligent;

public unsafe partial struct SpecializationConstant
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("SHADER_TYPE")]
    public uint ShaderStages;

    [NativeTypeName("Uint32")]
    public uint Size;

    [NativeTypeName("const void *")]
    public void* pData;
}
