namespace Diligent;

public unsafe partial struct IDeviceObjectMethods
{
    [NativeTypeName("const DeviceObjectAttribs *(*)(struct IDeviceObject *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceObject*, DeviceObjectAttribs*> GetDesc;

    [NativeTypeName("Int32 (*)(struct IDeviceObject *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceObject*, int> GetUniqueID;

    [NativeTypeName("void (*)(struct IDeviceObject *, IObject *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceObject*, IObject*, void> SetUserData;

    [NativeTypeName("IObject *(*)(struct IDeviceObject *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceObject*, IObject*> GetUserData;
}
