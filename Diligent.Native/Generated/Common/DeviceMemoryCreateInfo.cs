namespace Diligent;

public unsafe partial struct DeviceMemoryCreateInfo
{
    public DeviceMemoryDesc Desc;

    [NativeTypeName("Uint64")]
    public ulong InitialSize;

    public IDeviceObject** ppCompatibleResources;

    [NativeTypeName("Uint32")]
    public uint NumResources;
}
