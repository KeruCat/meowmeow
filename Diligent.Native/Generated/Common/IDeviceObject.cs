namespace Diligent;

public unsafe partial struct IDeviceObject
{
    [NativeTypeName("struct IDeviceObjectVtbl *")]
    public IDeviceObjectVtbl* pVtbl;
}
