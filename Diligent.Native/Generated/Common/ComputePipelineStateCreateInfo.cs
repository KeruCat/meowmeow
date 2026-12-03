namespace Diligent;

public unsafe partial struct ComputePipelineStateCreateInfo
{
    [NativeTypeName("struct PipelineStateCreateInfo")]
    public PipelineStateCreateInfo _PipelineStateCreateInfo;

    public IShader* pCS;
}
