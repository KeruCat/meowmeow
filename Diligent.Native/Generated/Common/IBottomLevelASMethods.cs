namespace Diligent;

public unsafe partial struct IBottomLevelASMethods
{
    [NativeTypeName("Uint32 (*)(struct IBottomLevelAS *, const Char *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBottomLevelAS*, sbyte*, uint> GetGeometryDescIndex;

    [NativeTypeName("Uint32 (*)(struct IBottomLevelAS *, const Char *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBottomLevelAS*, sbyte*, uint> GetGeometryIndex;

    [NativeTypeName("Uint32 (*)(struct IBottomLevelAS *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBottomLevelAS*, uint> GetActualGeometryCount;

    [NativeTypeName("const ScratchBufferSizes *(*)(struct IBottomLevelAS *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBottomLevelAS*, ScratchBufferSizes*> GetScratchBufferSizes;

    [NativeTypeName("Uint64 (*)(struct IBottomLevelAS *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBottomLevelAS*, ulong> GetNativeHandle;

    [NativeTypeName("void (*)(struct IBottomLevelAS *, RESOURCE_STATE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBottomLevelAS*, uint, void> SetState;

    [NativeTypeName("RESOURCE_STATE (*)(struct IBottomLevelAS *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBottomLevelAS*, uint> GetState;
}
