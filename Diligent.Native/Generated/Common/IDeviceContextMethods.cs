namespace Diligent;

public unsafe partial struct IDeviceContextMethods
{
    [NativeTypeName("const DeviceContextDesc *(*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, DeviceContextDesc*> GetDesc;

    [NativeTypeName("void (*)(struct IDeviceContext *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, uint, void> Begin;

    [NativeTypeName("void (*)(struct IDeviceContext *, IPipelineState *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IPipelineState*, void> SetPipelineState;

    [NativeTypeName("void (*)(struct IDeviceContext *, IShaderResourceBinding *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IShaderResourceBinding*, void> TransitionShaderResources;

    [NativeTypeName("void (*)(struct IDeviceContext *, IShaderResourceBinding *, RESOURCE_STATE_TRANSITION_MODE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IShaderResourceBinding*, byte, void> CommitShaderResources;

    [NativeTypeName("void (*)(struct IDeviceContext *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, uint, void> SetStencilRef;

    [NativeTypeName("void (*)(struct IDeviceContext *, const float *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, float*, void> SetBlendFactors;

    [NativeTypeName("void (*)(struct IDeviceContext *, Uint32, Uint32, IBuffer *const *, const Uint64 *, RESOURCE_STATE_TRANSITION_MODE, SET_VERTEX_BUFFERS_FLAGS) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, uint, uint, IBuffer**, ulong*, byte, byte, void> SetVertexBuffers;

    [NativeTypeName("void (*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, void> InvalidateState;

    [NativeTypeName("void (*)(struct IDeviceContext *, IBuffer *, Uint64, RESOURCE_STATE_TRANSITION_MODE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IBuffer*, ulong, byte, void> SetIndexBuffer;

    [NativeTypeName("void (*)(struct IDeviceContext *, Uint32, const Viewport *, Uint32, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, uint, Viewport*, uint, uint, void> SetViewports;

    [NativeTypeName("void (*)(struct IDeviceContext *, Uint32, const Rect *, Uint32, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, uint, Rect*, uint, uint, void> SetScissorRects;

    [NativeTypeName("void (*)(struct IDeviceContext *, Uint32, ITextureView **, ITextureView *, RESOURCE_STATE_TRANSITION_MODE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, uint, ITextureView**, ITextureView*, byte, void> SetRenderTargets;

    [NativeTypeName("void (*)(struct IDeviceContext *, const SetRenderTargetsAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, SetRenderTargetsAttribs*, void> SetRenderTargetsExt;

    [NativeTypeName("void (*)(struct IDeviceContext *, const BeginRenderPassAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, BeginRenderPassAttribs*, void> BeginRenderPass;

    [NativeTypeName("void (*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, void> NextSubpass;

    [NativeTypeName("void (*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, void> EndRenderPass;

    [NativeTypeName("void (*)(struct IDeviceContext *, const DrawAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, DrawAttribs*, void> Draw;

    [NativeTypeName("void (*)(struct IDeviceContext *, const DrawIndexedAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, DrawIndexedAttribs*, void> DrawIndexed;

    [NativeTypeName("void (*)(struct IDeviceContext *, const DrawIndirectAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, DrawIndirectAttribs*, void> DrawIndirect;

    [NativeTypeName("void (*)(struct IDeviceContext *, const DrawIndexedIndirectAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, DrawIndexedIndirectAttribs*, void> DrawIndexedIndirect;

    [NativeTypeName("void (*)(struct IDeviceContext *, const DrawMeshAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, DrawMeshAttribs*, void> DrawMesh;

    [NativeTypeName("void (*)(struct IDeviceContext *, const DrawMeshIndirectAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, DrawMeshIndirectAttribs*, void> DrawMeshIndirect;

    [NativeTypeName("void (*)(struct IDeviceContext *, const MultiDrawAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, MultiDrawAttribs*, void> MultiDraw;

    [NativeTypeName("void (*)(struct IDeviceContext *, const MultiDrawIndexedAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, MultiDrawIndexedAttribs*, void> MultiDrawIndexed;

    [NativeTypeName("void (*)(struct IDeviceContext *, const DispatchComputeAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, DispatchComputeAttribs*, void> DispatchCompute;

    [NativeTypeName("void (*)(struct IDeviceContext *, const DispatchComputeIndirectAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, DispatchComputeIndirectAttribs*, void> DispatchComputeIndirect;

    [NativeTypeName("void (*)(struct IDeviceContext *, const DispatchTileAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, DispatchTileAttribs*, void> DispatchTile;

    [NativeTypeName("void (*)(struct IDeviceContext *, Uint32 *, Uint32 *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, uint*, uint*, void> GetTileSize;

    [NativeTypeName("void (*)(struct IDeviceContext *, ITextureView *, CLEAR_DEPTH_STENCIL_FLAGS, float, Uint8, RESOURCE_STATE_TRANSITION_MODE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, ITextureView*, uint, float, byte, byte, void> ClearDepthStencil;

    [NativeTypeName("void (*)(struct IDeviceContext *, ITextureView *, const void *, RESOURCE_STATE_TRANSITION_MODE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, ITextureView*, void*, byte, void> ClearRenderTarget;

    [NativeTypeName("void (*)(struct IDeviceContext *, ICommandList **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, ICommandList**, void> FinishCommandList;

    [NativeTypeName("void (*)(struct IDeviceContext *, Uint32, ICommandList *const *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, uint, ICommandList**, void> ExecuteCommandLists;

    [NativeTypeName("void (*)(struct IDeviceContext *, IFence *, Uint64) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IFence*, ulong, void> EnqueueSignal;

    [NativeTypeName("void (*)(struct IDeviceContext *, IFence *, Uint64) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IFence*, ulong, void> DeviceWaitForFence;

    [NativeTypeName("void (*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, void> WaitForIdle;

    [NativeTypeName("void (*)(struct IDeviceContext *, IQuery *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IQuery*, void> BeginQuery;

    [NativeTypeName("void (*)(struct IDeviceContext *, IQuery *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IQuery*, void> EndQuery;

    [NativeTypeName("void (*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, void> Flush;

    [NativeTypeName("void (*)(struct IDeviceContext *, IBuffer *, Uint64, Uint64, const void *, RESOURCE_STATE_TRANSITION_MODE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IBuffer*, ulong, ulong, void*, byte, void> UpdateBuffer;

    [NativeTypeName("void (*)(struct IDeviceContext *, IBuffer *, Uint64, RESOURCE_STATE_TRANSITION_MODE, IBuffer *, Uint64, Uint64, RESOURCE_STATE_TRANSITION_MODE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IBuffer*, ulong, byte, IBuffer*, ulong, ulong, byte, void> CopyBuffer;

    [NativeTypeName("void (*)(struct IDeviceContext *, IBuffer *, MAP_TYPE, MAP_FLAGS, PVoid *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IBuffer*, byte, byte, void**, void> MapBuffer;

    [NativeTypeName("void (*)(struct IDeviceContext *, IBuffer *, MAP_TYPE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IBuffer*, byte, void> UnmapBuffer;

    [NativeTypeName("void (*)(struct IDeviceContext *, ITexture *, Uint32, Uint32, const Box *, const TextureSubResData *, RESOURCE_STATE_TRANSITION_MODE, RESOURCE_STATE_TRANSITION_MODE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, ITexture*, uint, uint, Box*, TextureSubResData*, byte, byte, void> UpdateTexture;

    [NativeTypeName("void (*)(struct IDeviceContext *, const CopyTextureAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, CopyTextureAttribs*, void> CopyTexture;

    [NativeTypeName("void (*)(struct IDeviceContext *, ITexture *, Uint32, Uint32, MAP_TYPE, MAP_FLAGS, const Box *, MappedTextureSubresource *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, ITexture*, uint, uint, byte, byte, Box*, MappedTextureSubresource*, void> MapTextureSubresource;

    [NativeTypeName("void (*)(struct IDeviceContext *, ITexture *, Uint32, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, ITexture*, uint, uint, void> UnmapTextureSubresource;

    [NativeTypeName("void (*)(struct IDeviceContext *, ITextureView *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, ITextureView*, void> GenerateMips;

    [NativeTypeName("void (*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, void> FinishFrame;

    [NativeTypeName("Uint64 (*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, ulong> GetFrameNumber;

    [NativeTypeName("void (*)(struct IDeviceContext *, Uint32, const StateTransitionDesc *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, uint, StateTransitionDesc*, void> TransitionResourceStates;

    [NativeTypeName("void (*)(struct IDeviceContext *, ITexture *, ITexture *, const ResolveTextureSubresourceAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, ITexture*, ITexture*, ResolveTextureSubresourceAttribs*, void> ResolveTextureSubresource;

    [NativeTypeName("void (*)(struct IDeviceContext *, const BuildBLASAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, BuildBLASAttribs*, void> BuildBLAS;

    [NativeTypeName("void (*)(struct IDeviceContext *, const BuildTLASAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, BuildTLASAttribs*, void> BuildTLAS;

    [NativeTypeName("void (*)(struct IDeviceContext *, const CopyBLASAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, CopyBLASAttribs*, void> CopyBLAS;

    [NativeTypeName("void (*)(struct IDeviceContext *, const CopyTLASAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, CopyTLASAttribs*, void> CopyTLAS;

    [NativeTypeName("void (*)(struct IDeviceContext *, const WriteBLASCompactedSizeAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, WriteBLASCompactedSizeAttribs*, void> WriteBLASCompactedSize;

    [NativeTypeName("void (*)(struct IDeviceContext *, const WriteTLASCompactedSizeAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, WriteTLASCompactedSizeAttribs*, void> WriteTLASCompactedSize;

    [NativeTypeName("void (*)(struct IDeviceContext *, const TraceRaysAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, TraceRaysAttribs*, void> TraceRays;

    [NativeTypeName("void (*)(struct IDeviceContext *, const TraceRaysIndirectAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, TraceRaysIndirectAttribs*, void> TraceRaysIndirect;

    [NativeTypeName("void (*)(struct IDeviceContext *, IShaderBindingTable *, const UpdateIndirectRTBufferAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IShaderBindingTable*, UpdateIndirectRTBufferAttribs*, void> UpdateSBT;

    [NativeTypeName("void (*)(struct IDeviceContext *, IObject *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IObject*, void> SetUserData;

    [NativeTypeName("IObject *(*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, IObject*> GetUserData;

    [NativeTypeName("void (*)(struct IDeviceContext *, const Char *, const float *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, sbyte*, float*, void> BeginDebugGroup;

    [NativeTypeName("void (*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, void> EndDebugGroup;

    [NativeTypeName("void (*)(struct IDeviceContext *, const Char *, const float *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, sbyte*, float*, void> InsertDebugLabel;

    [NativeTypeName("ICommandQueue *(*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, ICommandQueue*> LockCommandQueue;

    [NativeTypeName("void (*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, void> UnlockCommandQueue;

    [NativeTypeName("void (*)(struct IDeviceContext *, SHADING_RATE, SHADING_RATE_COMBINER, SHADING_RATE_COMBINER) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, byte, byte, byte, void> SetShadingRate;

    [NativeTypeName("void (*)(struct IDeviceContext *, const BindSparseResourceMemoryAttribs *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, BindSparseResourceMemoryAttribs*, void> BindSparseResourceMemory;

    [NativeTypeName("void (*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, void> ClearStats;

    [NativeTypeName("const DeviceContextStats *(*)(struct IDeviceContext *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDeviceContext*, DeviceContextStats*> GetStats;
}
