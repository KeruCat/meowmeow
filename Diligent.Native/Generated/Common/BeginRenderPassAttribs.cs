namespace Diligent;

public unsafe partial struct BeginRenderPassAttribs
{
    public IRenderPass* pRenderPass;

    public IFramebuffer* pFramebuffer;

    [NativeTypeName("Uint32")]
    public uint ClearValueCount;

    public OptimizedClearValue* pClearValues;

    [NativeTypeName("RESOURCE_STATE_TRANSITION_MODE")]
    public byte StateTransitionMode;
}
