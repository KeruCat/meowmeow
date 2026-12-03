namespace Diligent;

public unsafe partial struct ResourceMappingEntry
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    public IDeviceObject* pObject;

    [NativeTypeName("Uint32")]
    public uint ArrayIndex;
}
