namespace Diligent;

public partial struct PipelineStateDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("PIPELINE_TYPE")]
    public byte PipelineType;

    [NativeTypeName("Uint32")]
    public uint SRBAllocationGranularity;

    [NativeTypeName("Uint64")]
    public ulong ImmediateContextMask;

    public PipelineResourceLayoutDesc ResourceLayout;
}
