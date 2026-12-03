namespace Diligent;

public partial struct FenceDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("FENCE_TYPE")]
    public byte Type;
}
