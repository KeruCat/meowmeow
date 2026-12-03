namespace Diligent;

public unsafe partial struct ITopLevelASMethods
{
    [NativeTypeName("Bool (*)(struct ITopLevelAS *, const Char *, TLASInstanceDesc *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITopLevelAS*, sbyte*, TLASInstanceDesc*, byte> GetInstanceDesc;

    [NativeTypeName("const TLASBuildInfo *(*)(struct ITopLevelAS *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITopLevelAS*, TLASBuildInfo*> GetBuildInfo;

    [NativeTypeName("const ScratchBufferSizes *(*)(struct ITopLevelAS *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITopLevelAS*, ScratchBufferSizes*> GetScratchBufferSizes;

    [NativeTypeName("Uint64 (*)(struct ITopLevelAS *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITopLevelAS*, ulong> GetNativeHandle;

    [NativeTypeName("void (*)(struct ITopLevelAS *, RESOURCE_STATE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITopLevelAS*, uint, void> SetState;

    [NativeTypeName("RESOURCE_STATE (*)(struct ITopLevelAS *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITopLevelAS*, uint> GetState;
}
