namespace Diligent;

public unsafe partial struct IResourceMappingMethods
{
    [NativeTypeName("void (*)(struct IResourceMapping *, const Char *, IDeviceObject *, Bool) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IResourceMapping*, sbyte*, IDeviceObject*, byte, void> AddResource;

    [NativeTypeName("void (*)(struct IResourceMapping *, const Char *, Uint32, IDeviceObject *const *, Uint32, Bool) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IResourceMapping*, sbyte*, uint, IDeviceObject**, uint, byte, void> AddResourceArray;

    [NativeTypeName("void (*)(struct IResourceMapping *, const Char *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IResourceMapping*, sbyte*, uint, void> RemoveResourceByName;

    [NativeTypeName("IDeviceObject *(*)(struct IResourceMapping *, const Char *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IResourceMapping*, sbyte*, uint, IDeviceObject*> GetResource;

    [NativeTypeName("size_t (*)(struct IResourceMapping *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IResourceMapping*, nuint> GetSize;
}
