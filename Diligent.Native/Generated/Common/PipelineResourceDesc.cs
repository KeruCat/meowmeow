namespace Diligent;

public unsafe partial struct PipelineResourceDesc
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("SHADER_TYPE")]
    public uint ShaderStages;

    [NativeTypeName("Uint32")]
    public uint ArraySize;

    [NativeTypeName("SHADER_RESOURCE_TYPE")]
    public byte ResourceType;

    [NativeTypeName("SHADER_RESOURCE_VARIABLE_TYPE")]
    public byte VarType;

    [NativeTypeName("PIPELINE_RESOURCE_FLAGS")]
    public byte Flags;

    public WebGPUResourceAttribs WebGPUAttribs;
}
