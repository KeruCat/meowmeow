namespace Diligent;

public unsafe partial struct PipelineStateCreateInfo
{
    public PipelineStateDesc PSODesc;

    [NativeTypeName("PSO_CREATE_FLAGS")]
    public uint Flags;

    [NativeTypeName("Uint32")]
    public uint ResourceSignaturesCount;

    public IPipelineResourceSignature** ppResourceSignatures;

    [NativeTypeName("Uint32")]
    public uint NumSpecializationConstants;

    [NativeTypeName("const SpecializationConstant *")]
    public SpecializationConstant* pSpecializationConstants;

    public IPipelineStateCache* pPSOCache;

    public void* pInternalData;
}
