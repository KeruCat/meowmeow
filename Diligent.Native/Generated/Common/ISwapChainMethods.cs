namespace Diligent;

public unsafe partial struct ISwapChainMethods
{
    [NativeTypeName("void (*)(struct ISwapChain *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ISwapChain*, uint, void> Present;

    [NativeTypeName("const SwapChainDesc *(*)(struct ISwapChain *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ISwapChain*, SwapChainDesc*> GetDesc;

    [NativeTypeName("void (*)(struct ISwapChain *, Uint32, Uint32, SURFACE_TRANSFORM) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ISwapChain*, uint, uint, uint, void> Resize;

    [NativeTypeName("void (*)(struct ISwapChain *, const DisplayModeAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ISwapChain*, DisplayModeAttribs*, void> SetFullscreenMode;

    [NativeTypeName("void (*)(struct ISwapChain *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ISwapChain*, void> SetWindowedMode;

    [NativeTypeName("void (*)(struct ISwapChain *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ISwapChain*, uint, void> SetMaximumFrameLatency;

    [NativeTypeName("ITextureView *(*)(struct ISwapChain *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ISwapChain*, ITextureView*> GetCurrentBackBufferRTV;

    [NativeTypeName("ITextureView *(*)(struct ISwapChain *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ISwapChain*, ITextureView*> GetDepthBufferDSV;
}
