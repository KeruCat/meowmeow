namespace Diligent;

public unsafe partial struct GraphicsPipelineStateCreateInfo
{
    [NativeTypeName("struct PipelineStateCreateInfo")]
    public PipelineStateCreateInfo _PipelineStateCreateInfo;

    public GraphicsPipelineDesc GraphicsPipeline;

    public IShader* pVS;

    public IShader* pPS;

    public IShader* pDS;

    public IShader* pHS;

    public IShader* pGS;

    public IShader* pAS;

    public IShader* pMS;
}
