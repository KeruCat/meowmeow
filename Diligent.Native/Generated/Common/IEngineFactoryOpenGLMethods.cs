namespace Diligent;

public unsafe partial struct IEngineFactoryOpenGLMethods
{
    [NativeTypeName("void (*)(struct IEngineFactoryOpenGL *, const EngineGLCreateInfo *, IRenderDevice **, IDeviceContext **, const SwapChainDesc *, ISwapChain **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactoryOpenGL*, EngineGLCreateInfo*, IRenderDevice**, IDeviceContext**, SwapChainDesc*, ISwapChain**, void> CreateDeviceAndSwapChainGL;

    [NativeTypeName("void (*)(struct IEngineFactoryOpenGL *, IHLSL2GLSLConverter **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactoryOpenGL*, IHLSL2GLSLConverter**, void> CreateHLSL2GLSLConverter;

    [NativeTypeName("void (*)(struct IEngineFactoryOpenGL *, const EngineGLCreateInfo *, IRenderDevice **, IDeviceContext **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactoryOpenGL*, EngineGLCreateInfo*, IRenderDevice**, IDeviceContext**, void> AttachToActiveGLContext;
}
