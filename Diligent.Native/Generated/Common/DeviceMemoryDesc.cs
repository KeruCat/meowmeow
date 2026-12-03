namespace Diligent;

public partial struct DeviceMemoryDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("DEVICE_MEMORY_TYPE")]
    public byte Type;

    [NativeTypeName("Uint64")]
    public ulong PageSize;

    [NativeTypeName("Uint64")]
    public ulong ImmediateContextMask;
}
