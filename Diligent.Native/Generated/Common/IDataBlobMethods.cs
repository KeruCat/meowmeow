namespace Diligent;

public unsafe partial struct IDataBlobMethods
{
    [NativeTypeName("void (*)(struct IDataBlob *, size_t) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDataBlob*, nuint, void> Resize;

    [NativeTypeName("size_t (*)(struct IDataBlob *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDataBlob*, nuint> GetSize;

    [NativeTypeName("void *(*)(struct IDataBlob *, size_t) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDataBlob*, nuint, void*> GetDataPtr;

    [NativeTypeName("const void *(*)(struct IDataBlob *, size_t) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDataBlob*, nuint, void*> GetConstDataPtr;
}
