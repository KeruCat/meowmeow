using Diligent;

namespace DiligentNet;

/// <summary>The images that are shown in a window.</summary>
public sealed unsafe class SwapChain : DiligentObject
{
    // The views belong to the swap chain; wrappers are reused so a frame does not allocate.
    private readonly Dictionary<nint, TextureView> _views = new();

    internal SwapChain(nint handle) : base(handle, owned: true) { }

    public uint Width
    {
        get
        {
            var swapChain = (ISwapChain*)Handle;
            return swapChain->pVtbl->SwapChain.GetDesc(swapChain)->Width;
        }
    }

    public uint Height
    {
        get
        {
            var swapChain = (ISwapChain*)Handle;
            return swapChain->pVtbl->SwapChain.GetDesc(swapChain)->Height;
        }
    }

    /// <summary>The render target of the frame that is drawn now. It changes after every Present.</summary>
    public TextureView CurrentBackBuffer
    {
        get
        {
            var swapChain = (ISwapChain*)Handle;
            var view = swapChain->pVtbl->SwapChain.GetCurrentBackBufferRTV(swapChain);
            return Wrap(view) ?? throw DiligentException.Failed("The swap chain has no current back buffer.");
        }
    }

    /// <summary>The depth buffer, or null when the swap chain was created without one.</summary>
    public TextureView? DepthBuffer
    {
        get
        {
            var swapChain = (ISwapChain*)Handle;
            return Wrap(swapChain->pVtbl->SwapChain.GetDepthBufferDSV(swapChain));
        }
    }

    /// <param name="syncInterval">1 = wait for the screen refresh (vsync), 0 = do not wait.</param>
    public void Present(uint syncInterval = 1)
    {
        var swapChain = (ISwapChain*)Handle;
        swapChain->pVtbl->SwapChain.Present(swapChain, syncInterval);
    }

    /// <summary>Call when the window size changes.</summary>
    public void Resize(uint width, uint height)
    {
        var swapChain = (ISwapChain*)Handle;
        swapChain->pVtbl->SwapChain.Resize(swapChain, width, height, (uint)_SURFACE_TRANSFORM.SURFACE_TRANSFORM_OPTIMAL);
        _views.Clear();   // the old back buffers are gone
    }

    private TextureView? Wrap(ITextureView* view)
    {
        if (view == null) return null;

        var key = (nint)view;
        if (!_views.TryGetValue(key, out var wrapper))
            _views[key] = wrapper = new TextureView(key, owner: this);
        return wrapper;
    }
}
