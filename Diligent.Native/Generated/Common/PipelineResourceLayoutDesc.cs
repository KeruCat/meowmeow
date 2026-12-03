namespace Diligent;

public unsafe partial struct PipelineResourceLayoutDesc
{
    [NativeTypeName("SHADER_RESOURCE_VARIABLE_TYPE")]
    public byte DefaultVariableType;

    [NativeTypeName("SHADER_TYPE")]
    public uint DefaultVariableMergeStages;

    [NativeTypeName("Uint32")]
    public uint NumVariables;

    [NativeTypeName("const ShaderResourceVariableDesc *")]
    public ShaderResourceVariableDesc* Variables;

    [NativeTypeName("Uint32")]
    public uint NumImmutableSamplers;

    [NativeTypeName("const ImmutableSamplerDesc *")]
    public ImmutableSamplerDesc* ImmutableSamplers;
}
