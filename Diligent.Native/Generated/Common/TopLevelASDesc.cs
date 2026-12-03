namespace Diligent;

public partial struct TopLevelASDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("Uint32")]
    public uint MaxInstanceCount;

    [NativeTypeName("RAYTRACING_BUILD_AS_FLAGS")]
    public byte Flags;

    [NativeTypeName("Uint64")]
    public ulong CompactedSize;

    [NativeTypeName("Uint64")]
    public ulong ImmediateContextMask;
}
