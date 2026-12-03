namespace Diligent;

public unsafe partial struct IBufferMethods
{
    [NativeTypeName("void (*)(struct IBuffer *, const BufferViewDesc *, IBufferView **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBuffer*, BufferViewDesc*, IBufferView**, void> CreateView;

    [NativeTypeName("IBufferView *(*)(struct IBuffer *, BUFFER_VIEW_TYPE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBuffer*, byte, IBufferView*> GetDefaultView;

    [NativeTypeName("Uint64 (*)(struct IBuffer *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBuffer*, ulong> GetNativeHandle;

    [NativeTypeName("void (*)(struct IBuffer *, RESOURCE_STATE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBuffer*, uint, void> SetState;

    [NativeTypeName("RESOURCE_STATE (*)(struct IBuffer *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBuffer*, uint> GetState;

    [NativeTypeName("MEMORY_PROPERTIES (*)(struct IBuffer *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBuffer*, uint> GetMemoryProperties;

    [NativeTypeName("void (*)(struct IBuffer *, Uint64, Uint64) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBuffer*, ulong, ulong, void> FlushMappedRange;

    [NativeTypeName("void (*)(struct IBuffer *, Uint64, Uint64) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBuffer*, ulong, ulong, void> InvalidateMappedRange;

    [NativeTypeName("const SparseBufferProperties *(*)(struct IBuffer *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBuffer*, SparseBufferProperties*> GetSparseProperties;
}
