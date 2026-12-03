namespace Diligent;

public partial struct ICommandListVtbl
{
    [NativeTypeName("struct IObjectMethods")]
    public IObjectMethods Object;

    [NativeTypeName("struct IDeviceObjectMethods")]
    public IDeviceObjectMethods DeviceObject;
}
