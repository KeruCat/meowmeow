namespace Diligent;

public unsafe partial struct IFileStreamMethods
{
    [NativeTypeName("_Bool (*)(struct IFileStream *, void *, size_t) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IFileStream*, void*, nuint, byte> Read;

    [NativeTypeName("void (*)(struct IFileStream *, IDataBlob *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IFileStream*, IDataBlob*, void> ReadBlob;

    [NativeTypeName("_Bool (*)(struct IFileStream *, const void *, size_t) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IFileStream*, void*, nuint, byte> Write;

    [NativeTypeName("size_t (*)(struct IFileStream *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IFileStream*, nuint> GetSize;

    [NativeTypeName("size_t (*)(struct IFileStream *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IFileStream*, nuint> GetPos;

    [NativeTypeName("_Bool (*)(struct IFileStream *, size_t, int) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IFileStream*, nuint, int, byte> SetPos;

    [NativeTypeName("_Bool (*)(struct IFileStream *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IFileStream*, byte> IsValid;
}
