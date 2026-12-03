namespace Diligent;

public unsafe partial struct SetRenderTargetsAttribs
{
    [NativeTypeName("Uint32")]
    public uint NumRenderTargets;

    public ITextureView** ppRenderTargets;

    public ITextureView* pDepthStencil;

    public ITextureView* pShadingRateMap;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte StateTransitionMode;
}
