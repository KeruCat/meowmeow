namespace Diligent;

public unsafe partial struct TilePipelineStateCreateInfo
{
    [NativeTypeName("struct PipelineStateCreateInfo")]
    public PipelineStateCreateInfo _PipelineStateCreateInfo;

    public TilePipelineDesc TilePipeline;

    public IShader* pTS;
}
