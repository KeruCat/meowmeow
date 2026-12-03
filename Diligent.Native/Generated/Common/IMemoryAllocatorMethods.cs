namespace Diligent;

public unsafe partial struct IMemoryAllocatorMethods
{
    [NativeTypeName("void *(*)(struct IMemoryAllocator *, size_t, const Char *, const char *, const Int32)")]
    public delegate* unmanaged[Cdecl]<IMemoryAllocator*, nuint, sbyte*, sbyte*, int, void*> Allocate;

    [NativeTypeName("void (*)(struct IMemoryAllocator *, void *)")]
    public delegate* unmanaged[Cdecl]<IMemoryAllocator*, void*, void> Free;

    [NativeTypeName("void *(*)(struct IMemoryAllocator *, size_t, size_t, const Char *, const char *, const Int32)")]
    public delegate* unmanaged[Cdecl]<IMemoryAllocator*, nuint, nuint, sbyte*, sbyte*, int, void*> AllocateAligned;

    [NativeTypeName("void (*)(struct IMemoryAllocator *, void *)")]
    public delegate* unmanaged[Cdecl]<IMemoryAllocator*, void*, void> FreeAligned;
}
