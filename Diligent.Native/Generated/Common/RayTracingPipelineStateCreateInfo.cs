namespace Diligent;

public unsafe partial struct RayTracingPipelineStateCreateInfo
{
    [NativeTypeName("struct PipelineStateCreateInfo")]
    public PipelineStateCreateInfo _PipelineStateCreateInfo;

    public RayTracingPipelineDesc RayTracingPipeline;

    [NativeTypeName("const RayTracingGeneralShaderGroup *")]
    public RayTracingGeneralShaderGroup* pGeneralShaders;

    [NativeTypeName("Uint32")]
    public uint GeneralShaderCount;

    [NativeTypeName("const RayTracingTriangleHitShaderGroup *")]
    public RayTracingTriangleHitShaderGroup* pTriangleHitShaders;

    [NativeTypeName("Uint32")]
    public uint TriangleHitShaderCount;

    [NativeTypeName("const RayTracingProceduralHitShaderGroup *")]
    public RayTracingProceduralHitShaderGroup* pProceduralHitShaders;

    [NativeTypeName("Uint32")]
    public uint ProceduralHitShaderCount;

    [NativeTypeName("const Char *")]
    public sbyte* pShaderRecordName;

    [NativeTypeName("Uint32")]
    public uint MaxAttributeSize;

    [NativeTypeName("Uint32")]
    public uint MaxPayloadSize;
}
