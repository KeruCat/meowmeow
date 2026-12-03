namespace Diligent;

public unsafe partial struct ITextureViewMethods
{
    [NativeTypeName("void (*)(struct ITextureView *, struct ISampler *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITextureView*, ISampler*, void> SetSampler;

    [NativeTypeName("struct ISampler *(*)(struct ITextureView *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITextureView*, ISampler*> GetSampler;

    [NativeTypeName("struct ITexture *(*)(struct ITextureView *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ITextureView*, ITexture*> GetTexture;
}
