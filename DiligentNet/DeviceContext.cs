using Diligent;
using DiligentNet.Native;

namespace DiligentNet;

/// <summary>Records and submits GPU commands.</summary>
public sealed unsafe class DeviceContext : DiligentObject
{
    // Diligent moves resources to the state a command needs by itself. Simplest, and right for most code.
    private const byte Transition = (byte)_RESOURCE_STATE_TRANSITION_MODE.RESOURCE_STATE_TRANSITION_MODE_TRANSITION;

    internal DeviceContext(nint handle, bool owned) : base(handle, owned) { }

    /// <summary>Makes <paramref name="renderTarget"/> (and optionally a depth buffer) the target of the next draw and clear calls.</summary>
    public void SetRenderTarget(TextureView renderTarget, TextureView? depthStencil = null)
    {
        ArgumentNullException.ThrowIfNull(renderTarget);

        var context = (IDeviceContext*)Handle;
        var rtv = (ITextureView*)renderTarget.Handle;
        var dsv = depthStencil is null ? null : (ITextureView*)depthStencil.Handle;
        context->pVtbl->DeviceContext.SetRenderTargets(context, 1, &rtv, dsv, Transition);
    }

    /// <summary>Unbinds the render targets. Do this before copying from or reading a texture that is bound as a target.</summary>
    public void ResetRenderTargets()
    {
        var context = (IDeviceContext*)Handle;
        context->pVtbl->DeviceContext.SetRenderTargets(
            context, 0, null, null, (byte)_RESOURCE_STATE_TRANSITION_MODE.RESOURCE_STATE_TRANSITION_MODE_NONE);
    }

    public void ClearRenderTarget(TextureView renderTarget, float red, float green, float blue, float alpha = 1f)
    {
        ArgumentNullException.ThrowIfNull(renderTarget);

        var context = (IDeviceContext*)Handle;
        float* color = stackalloc float[4] { red, green, blue, alpha };
        context->pVtbl->DeviceContext.ClearRenderTarget(context, (ITextureView*)renderTarget.Handle, color, Transition);
    }

    public void ClearDepthStencil(TextureView depthStencil, float depth = 1f, byte stencil = 0)
    {
        ArgumentNullException.ThrowIfNull(depthStencil);

        var context = (IDeviceContext*)Handle;
        uint flags = (uint)(_CLEAR_DEPTH_STENCIL_FLAGS.CLEAR_DEPTH_FLAG | _CLEAR_DEPTH_STENCIL_FLAGS.CLEAR_STENCIL_FLAG);
        context->pVtbl->DeviceContext.ClearDepthStencil(context, (ITextureView*)depthStencil.Handle, flags, depth, stencil, Transition);
    }

    /// <summary>Copies the first mip level and slice of one texture into another of the same size and format.</summary>
    public void CopyTexture(Texture source, Texture destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        var attribs = Defaults.Of<CopyTextureAttribs>();
        attribs.pSrcTexture = (ITexture*)source.Handle;
        attribs.SrcTextureTransitionMode = Transition;
        attribs.pDstTexture = (ITexture*)destination.Handle;
        attribs.DstTextureTransitionMode = Transition;

        var context = (IDeviceContext*)Handle;
        context->pVtbl->DeviceContext.CopyTexture(context, &attribs);
    }

    /// <summary>
    /// Gives the CPU read access to a staging texture. The Vulkan backend never waits for the GPU here,
    /// so call <see cref="WaitForIdle"/> after the copy that filled the texture. Dispose the result to unmap.
    /// </summary>
    public MappedTexture MapTextureForRead(Texture texture, uint mipLevel = 0, uint arraySlice = 0)
    {
        ArgumentNullException.ThrowIfNull(texture);

        var context = (IDeviceContext*)Handle;
        MappedTextureSubresource mapped = default;
        context->pVtbl->DeviceContext.MapTextureSubresource(
            context, (ITexture*)texture.Handle, mipLevel, arraySlice,
            (byte)_MAP_TYPE.MAP_READ, (byte)_MAP_FLAGS.MAP_FLAG_DO_NOT_WAIT, null, &mapped);

        if (mapped.pData == null)
            throw DiligentException.Failed("Could not map the texture (is it a staging texture with CPU read access?).");

        return new MappedTexture(this, texture, mipLevel, arraySlice, (byte*)mapped.pData, mapped.Stride);
    }

    internal void Unmap(Texture texture, uint mipLevel, uint arraySlice)
    {
        var context = (IDeviceContext*)Handle;
        context->pVtbl->DeviceContext.UnmapTextureSubresource(context, (ITexture*)texture.Handle, mipLevel, arraySlice);
    }

    /// <summary>Sends the recorded commands to the GPU.</summary>
    public void Flush()
    {
        var context = (IDeviceContext*)Handle;
        context->pVtbl->DeviceContext.Flush(context);
    }

    /// <summary>Sends the commands and waits until the GPU has finished them.</summary>
    public void WaitForIdle()
    {
        var context = (IDeviceContext*)Handle;
        context->pVtbl->DeviceContext.Flush(context);
        context->pVtbl->DeviceContext.WaitForIdle(context);
    }

    /// <summary>Call once per frame after Present so Diligent can recycle per-frame resources.</summary>
    public void FinishFrame()
    {
        var context = (IDeviceContext*)Handle;
        context->pVtbl->DeviceContext.FinishFrame(context);
    }
}
