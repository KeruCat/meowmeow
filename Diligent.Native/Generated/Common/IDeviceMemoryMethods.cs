namespace Diligent;

public unsafe partial struct IDeviceMemoryMethods
{
    [NativeTypeName("Bool (*)(struct IDeviceMemory *, Uint64) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceMemory*, ulong, byte> Resize;

    [NativeTypeName("Uint64 (*)(struct IDeviceMemory *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceMemory*, ulong> GetCapacity;

    [NativeTypeName("Bool (*)(struct IDeviceMemory *, IDeviceObject *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceMemory*, IDeviceObject*, byte> IsCompatible;
}
