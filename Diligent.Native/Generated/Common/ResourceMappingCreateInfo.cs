namespace Diligent;

public unsafe partial struct ResourceMappingCreateInfo
{
    [NativeTypeName("const ResourceMappingEntry *")]
    public ResourceMappingEntry* pEntries;

    [NativeTypeName("Uint32")]
    public uint NumEntries;
}
