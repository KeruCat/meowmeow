namespace Diligent;

public partial struct PipelineStateCacheDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("PSO_CACHE_MODE")]
    public byte Mode;

    [NativeTypeName("PSO_CACHE_FLAGS")]
    public byte Flags;
}
