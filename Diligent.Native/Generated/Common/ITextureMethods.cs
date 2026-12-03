namespace Diligent;

public unsafe partial struct ITextureMethods
{
    [NativeTypeName("void (*)(struct ITexture *, const TextureViewDesc *, ITextureView **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITexture*, TextureViewDesc*, ITextureView**, void> CreateView;

    [NativeTypeName("ITextureView *(*)(struct ITexture *, TEXTURE_VIEW_TYPE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITexture*, byte, ITextureView*> GetDefaultView;

    [NativeTypeName("Uint64 (*)(struct ITexture *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITexture*, ulong> GetNativeHandle;

    [NativeTypeName("void (*)(struct ITexture *, RESOURCE_STATE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITexture*, uint, void> SetState;

    [NativeTypeName("RESOURCE_STATE (*)(struct ITexture *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITexture*, uint> GetState;

    [NativeTypeName("const SparseTextureProperties *(*)(struct ITexture *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITexture*, SparseTextureProperties*> GetSparseProperties;
}
