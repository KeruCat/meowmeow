namespace Diligent;

public partial struct DeviceContextCommandCounters
{
    [NativeTypeName("Uint32")]
    public uint SetPipelineState;

    [NativeTypeName("Uint32")]
    public uint CommitShaderResources;

    [NativeTypeName("Uint32")]
    public uint SetVertexBuffers;

    [NativeTypeName("Uint32")]
    public uint SetIndexBuffer;

    [NativeTypeName("Uint32")]
    public uint SetRenderTargets;

    [NativeTypeName("Uint32")]
    public uint SetBlendFactors;

    [NativeTypeName("Uint32")]
    public uint SetStencilRef;

    [NativeTypeName("Uint32")]
    public uint SetViewports;

    [NativeTypeName("Uint32")]
    public uint SetScissorRects;

    [NativeTypeName("Uint32")]
    public uint ClearRenderTarget;

    [NativeTypeName("Uint32")]
    public uint ClearDepthStencil;

    [NativeTypeName("Uint32")]
    public uint Draw;

    [NativeTypeName("Uint32")]
    public uint DrawIndexed;

    [NativeTypeName("Uint32")]
    public uint DrawIndirect;

    [NativeTypeName("Uint32")]
    public uint DrawIndexedIndirect;

    [NativeTypeName("Uint32")]
    public uint MultiDraw;

    [NativeTypeName("Uint32")]
    public uint MultiDrawIndexed;

    [NativeTypeName("Uint32")]
    public uint DispatchCompute;

    [NativeTypeName("Uint32")]
    public uint DispatchComputeIndirect;

    [NativeTypeName("Uint32")]
    public uint DispatchTile;

    [NativeTypeName("Uint32")]
    public uint DrawMesh;

    [NativeTypeName("Uint32")]
    public uint DrawMeshIndirect;

    [NativeTypeName("Uint32")]
    public uint BuildBLAS;

    [NativeTypeName("Uint32")]
    public uint BuildTLAS;

    [NativeTypeName("Uint32")]
    public uint CopyBLAS;

    [NativeTypeName("Uint32")]
    public uint CopyTLAS;

    [NativeTypeName("Uint32")]
    public uint WriteBLASCompactedSize;

    [NativeTypeName("Uint32")]
    public uint WriteTLASCompactedSize;

    [NativeTypeName("Uint32")]
    public uint TraceRays;

    [NativeTypeName("Uint32")]
    public uint TraceRaysIndirect;

    [NativeTypeName("Uint32")]
    public uint UpdateSBT;

    [NativeTypeName("Uint32")]
    public uint UpdateBuffer;

    [NativeTypeName("Uint32")]
    public uint CopyBuffer;

    [NativeTypeName("Uint32")]
    public uint MapBuffer;

    [NativeTypeName("Uint32")]
    public uint UpdateTexture;

    [NativeTypeName("Uint32")]
    public uint CopyTexture;

    [NativeTypeName("Uint32")]
    public uint MapTextureSubresource;

    [NativeTypeName("Uint32")]
    public uint BeginQuery;

    [NativeTypeName("Uint32")]
    public uint GenerateMips;

    [NativeTypeName("Uint32")]
    public uint ResolveTextureSubresource;

    [NativeTypeName("Uint32")]
    public uint BindSparseResourceMemory;
}
