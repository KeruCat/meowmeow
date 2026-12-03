#if ANDROID
namespace Diligent;

public unsafe partial struct IEngineFactoryMethods
{
    [NativeTypeName("const APIInfo *(*)(struct IEngineFactory *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactory*, APIInfo*> GetAPIInfo;

    [NativeTypeName("void (*)(struct IEngineFactory *, const Char *, struct IShaderSourceInputStreamFactory **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactory*, sbyte*, IShaderSourceInputStreamFactory**, void> CreateDefaultShaderSourceStreamFactory;

    [NativeTypeName("void (*)(struct IEngineFactory *, size_t, const void *, IDataBlob **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactory*, nuint, void*, IDataBlob**, void> CreateDataBlob;

    [NativeTypeName("void (*)(struct IEngineFactory *, Version, Uint32 *, GraphicsAdapterInfo *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactory*, Version, uint*, GraphicsAdapterInfo*, void> EnumerateAdapters;

    [NativeTypeName("void (*)(struct IEngineFactory *, const DearchiverCreateInfo *, struct IDearchiver **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactory*, DearchiverCreateInfo*, IDearchiver**, void> CreateDearchiver;

    [NativeTypeName("void (*)(struct IEngineFactory *, DebugMessageCallbackType) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactory*, delegate* unmanaged[Cdecl]<DEBUG_MESSAGE_SEVERITY, sbyte*, sbyte*, sbyte*, int, void>, void> SetMessageCallback;

    [NativeTypeName("void (*)(struct IEngineFactory *, _Bool) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactory*, byte, void> SetBreakOnError;

    [NativeTypeName("void (*)(struct IEngineFactory *, IMemoryAllocator *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactory*, IMemoryAllocator*, void> SetMemoryAllocator;

    [NativeTypeName("void (*)(struct IEngineFactory *, struct AAssetManager *, const char *, const char *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactory*, AAssetManager*, sbyte*, sbyte*, void> InitAndroidFileSystem;
}
#endif
