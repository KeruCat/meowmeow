using Diligent;
using DiligentNet;
using Silk.NET.Maths;
using Silk.NET.Windowing;

// A window that fades through colours: device -> swap chain -> clear -> present.
// Silk.NET only creates the window; GraphicsAPI.None means it does not create an OpenGL context of its own.
var options = WindowOptions.Default with
{
    Size = new Vector2D<int>(960, 540),
    Title = "DiligentNet: clear the screen",
    API = GraphicsAPI.None,
};

using var window = Window.Create(options);

GraphicsDevice? gpu = null;
SwapChain? swapChain = null;
float time = 0;

window.Load += () =>
{
    DiligentLog.Message += (severity, text) => Console.WriteLine($"[Diligent {severity}] {text}");

    gpu = GraphicsDevice.Create();
    swapChain = gpu.CreateSwapChain(GetNativeHandle(window)
    );
};

window.FramebufferResize += size =>
{
    // A minimized window reports 0x0; there is nothing to resize then.
    if (swapChain is not null && size.X > 0 && size.Y > 0)
        swapChain.Resize((uint)size.X, (uint)size.Y);
};

window.Render += delta =>
{
    if (gpu is null || swapChain is null) return;

    time += (float)delta;
    float red = 0.5f + 0.5f * MathF.Sin(time);
    float green = 0.5f + 0.5f * MathF.Sin(time + 2.1f);
    float blue = 0.5f + 0.5f * MathF.Sin(time + 4.2f);

    var target = swapChain.CurrentBackBuffer;
    var depth = swapChain.DepthBuffer;

    gpu.Context.SetRenderTarget(target, depth);
    gpu.Context.ClearRenderTarget(target, red, green, blue);
    if (depth is not null)
        gpu.Context.ClearDepthStencil(depth);

    swapChain.Present();
};

window.Closing += () =>
{
    // Release in this order: swap chain first, the device last.
    swapChain?.Dispose();
    gpu?.Dispose();
    swapChain = null;
    gpu = null;
};

window.Run();

static NativeWindowHandle GetNativeHandle(IWindow window)
{
    var native = window.Native ?? throw new InvalidOperationException("The window has no native handles.");

    if (native.Win32 is { } win32)
        return NativeWindowHandle.FromWin32(win32.Hwnd);
    if (native.X11 is { } x11)
        return NativeWindowHandle.FromX11(x11.Display, (uint)x11.Window);
    if (native.Wayland is { } wayland)
        return NativeWindowHandle.FromWayland(wayland.Display, wayland.Surface);

    throw new PlatformNotSupportedException("This window system is not supported yet.");
}
