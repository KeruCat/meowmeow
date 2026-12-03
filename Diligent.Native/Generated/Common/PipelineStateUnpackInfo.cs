namespace Diligent;

public unsafe partial struct PipelineStateUnpackInfo
{
    [NativeTypeName("struct IRenderDevice *")]
    public IRenderDevice* pDevice;

    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("PIPELINE_TYPE")]
    public byte PipelineType;

    [NativeTypeName("Uint32")]
    public uint SRBAllocationGranularity;

    [NativeTypeName("Uint64")]
    public ulong ImmediateContextMask;

    public IPipelineStateCache* pCache;

    [NativeTypeName("void (*)(PipelineStateCreateInfo *, void *)")]
    public delegate* unmanaged[Cdecl]<PipelineStateCreateInfo*, void*, void> ModifyPipelineStateCreateInfo;

    public void* pUserData;
}
