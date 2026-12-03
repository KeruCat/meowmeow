using System.Runtime.InteropServices;
using Diligent;
using DiligentNet.Native;

namespace DiligentNet;

/// <summary>
/// The graphics device and its immediate context: the starting point of everything.
/// Dispose swap chains and resources before the device.
/// </summary>
public sealed unsafe class GraphicsDevice : IDisposable
{
    private readonly IEngineFactoryVk* _factory;

    private GraphicsDevice(IEngineFactoryVk* factory, RenderDevice device, DeviceContext context)
    {
        _factory = factory;
        Device = device;
        Context = context;
    }

    public RenderDevice Device { get; }
    public DeviceContext Context { get; }

    public static GraphicsDevice Create(GraphicsBackend backend = GraphicsBackend.Vulkan, DeviceOptions? options = null)
    {
        if (backend != GraphicsBackend.Vulkan)
            throw new NotSupportedException($"{backend} is not supported yet.");
        options ??= new DeviceOptions();

        // The engine factory is a process-wide singleton owned by the library: it is not reference counted.
        nint library = NativeLibraries.Load(EngineBackend.Vulkan.LibraryName());
        nint export = NativeLibrary.GetExport(library, EngineBackend.Vulkan.FactoryExport());
        var factory = ((delegate* unmanaged<IEngineFactoryVk*>)export)();
        if (factory == null)
            throw new DiligentException("The Vulkan engine factory is not available.");

        DiligentLog.Attach((IEngineFactory*)factory);

        var info = Defaults.Of<EngineVkCreateInfo>();
        info._EngineCreateInfo.EnableValidation = options.EnableValidation ? (byte)1 : (byte)0;
        if (options.AdapterId is { } adapter)
            info._EngineCreateInfo.AdapterId = adapter;

        IRenderDevice* device = null;
        IDeviceContext* context = null;
        factory->pVtbl->EngineFactoryVk.CreateDeviceAndContextsVk(factory, &info, &device, &context);

        if (device == null || context == null)
        {
            if (device != null) ((IObject*)device)->pVtbl->Object.Release((IObject*)device);
            if (context != null) ((IObject*)context)->pVtbl->Object.Release((IObject*)context);
            throw DiligentException.Failed("Could not create the Vulkan device.");
        }

        return new GraphicsDevice(factory, new RenderDevice((nint)device, owned: true), new DeviceContext((nint)context, owned: true));
    }

    public SwapChain CreateSwapChain(NativeWindowHandle window, SwapChainOptions? options = null)
    {
        options ??= new SwapChainOptions();

        var desc = Defaults.Of<SwapChainDesc>();
        desc.Width = options.Width;
        desc.Height = options.Height;
        if (options.ColorFormat is { } color) desc.ColorBufferFormat = (ushort)color;
        if (options.DepthFormat is { } depth) desc.DepthBufferFormat = (ushort)depth;
        if (options.BufferCount is { } count) desc.BufferCount = count;

        var nativeWindow = window.ToNative();

        ISwapChain* swapChain = null;
        _factory->pVtbl->EngineFactoryVk.CreateSwapChainVk(
            _factory, (IRenderDevice*)Device.Handle, (IDeviceContext*)Context.Handle, &desc, &nativeWindow, &swapChain);

        if (swapChain == null)
            throw DiligentException.Failed("Could not create the swap chain.");

        return new SwapChain((nint)swapChain);
    }

    public void Dispose()
    {
        if (Context.IsDisposed) return;

        try { Context.WaitForIdle(); } catch { /* shutting down anyway */ }
        Context.Dispose();
        Device.Dispose();
    }
}
