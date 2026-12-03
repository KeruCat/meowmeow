namespace Diligent;

public unsafe partial struct ImmutableSamplerDesc
{
    [NativeTypeName("SHADER_TYPE")]
    public uint ShaderStages;

    [NativeTypeName("const Char *")]
    public sbyte* SamplerOrTextureName;

    [NativeTypeName("struct SamplerDesc")]
    public SamplerDesc Desc;
}
