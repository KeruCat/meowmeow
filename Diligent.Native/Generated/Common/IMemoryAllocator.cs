namespace Diligent;

public unsafe partial struct IMemoryAllocator
{
    [NativeTypeName("struct IMemoryAllocatorVtbl *")]
    public IMemoryAllocatorVtbl* pVtbl;
}
