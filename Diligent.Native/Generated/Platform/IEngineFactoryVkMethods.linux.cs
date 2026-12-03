#if !WINDOWS && !ANDROID
namespace Diligent;

public unsafe partial struct IEngineFactoryVkMethods
{
    [NativeTypeName("void (*)(struct IEngineFactoryVk *, const EngineVkCreateInfo *, IRenderDevice **, IDeviceContext **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactoryVk*, EngineVkCreateInfo*, IRenderDevice**, IDeviceContext**, void> CreateDeviceAndContextsVk;

    [NativeTypeName("void (*)(struct IEngineFactoryVk *, IRenderDevice *, IDeviceContext *, const SwapChainDesc *, const NativeWindow *, ISwapChain **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactoryVk*, IRenderDevice*, IDeviceContext*, SwapChainDesc*, LinuxNativeWindow*, ISwapChain**, void> CreateSwapChainVk;

    [NativeTypeName("void (*)(struct IEngineFactoryVk *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactoryVk*, void> EnableDeviceSimulation;

    [NativeTypeName("const Version *(*)(struct IEngineFactoryVk *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IEngineFactoryVk*, Version*> GetVulkanVersion;
}
#endif
