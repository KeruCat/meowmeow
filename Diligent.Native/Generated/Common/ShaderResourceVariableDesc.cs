namespace Diligent;

public unsafe partial struct ShaderResourceVariableDesc
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("SHADER_TYPE")]
    public uint ShaderStages;

    [NativeTypeName("SHADER_RESOURCE_VARIABLE_TYPE")]
    public byte Type;

    [NativeTypeName("SHADER_VARIABLE_FLAGS")]
    public byte Flags;
}
