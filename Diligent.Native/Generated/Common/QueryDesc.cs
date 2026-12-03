namespace Diligent;

public partial struct QueryDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("enum QUERY_TYPE")]
    public QUERY_TYPE Type;
}
