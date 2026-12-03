namespace Diligent;

public unsafe partial struct ShaderDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("SHADER_TYPE")]
    public uint ShaderType;

    [NativeTypeName("bool")]
    public byte UseCombinedTextureSamplers;

    [NativeTypeName("const Char *")]
    public sbyte* CombinedSamplerSuffix;
}
