namespace Diligent;

public unsafe partial struct IRenderDeviceMethods
{
    [NativeTypeName("void (*)(struct IRenderDevice *, const BufferDesc *, const BufferData *, IBuffer **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, BufferDesc*, BufferData*, IBuffer**, void> CreateBuffer;

    [NativeTypeName("void (*)(struct IRenderDevice *, const ShaderCreateInfo *, IShader **, IDataBlob **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, ShaderCreateInfo*, IShader**, IDataBlob**, void> CreateShader;

    [NativeTypeName("void (*)(struct IRenderDevice *, const TextureDesc *, const TextureData *, ITexture **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, TextureDesc*, TextureData*, ITexture**, void> CreateTexture;

    [NativeTypeName("void (*)(struct IRenderDevice *, const SamplerDesc *, ISampler **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, SamplerDesc*, ISampler**, void> CreateSampler;

    [NativeTypeName("void (*)(struct IRenderDevice *, const ResourceMappingCreateInfo *, IResourceMapping **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, ResourceMappingCreateInfo*, IResourceMapping**, void> CreateResourceMapping;

    [NativeTypeName("void (*)(struct IRenderDevice *, const GraphicsPipelineStateCreateInfo *, IPipelineState **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, GraphicsPipelineStateCreateInfo*, IPipelineState**, void> CreateGraphicsPipelineState;

    [NativeTypeName("void (*)(struct IRenderDevice *, const ComputePipelineStateCreateInfo *, IPipelineState **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, ComputePipelineStateCreateInfo*, IPipelineState**, void> CreateComputePipelineState;

    [NativeTypeName("void (*)(struct IRenderDevice *, const RayTracingPipelineStateCreateInfo *, IPipelineState **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, RayTracingPipelineStateCreateInfo*, IPipelineState**, void> CreateRayTracingPipelineState;

    [NativeTypeName("void (*)(struct IRenderDevice *, const TilePipelineStateCreateInfo *, IPipelineState **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, TilePipelineStateCreateInfo*, IPipelineState**, void> CreateTilePipelineState;

    [NativeTypeName("void (*)(struct IRenderDevice *, const FenceDesc *, IFence **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, FenceDesc*, IFence**, void> CreateFence;

    [NativeTypeName("void (*)(struct IRenderDevice *, const QueryDesc *, IQuery **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, QueryDesc*, IQuery**, void> CreateQuery;

    [NativeTypeName("void (*)(struct IRenderDevice *, const RenderPassDesc *, IRenderPass **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, RenderPassDesc*, IRenderPass**, void> CreateRenderPass;

    [NativeTypeName("void (*)(struct IRenderDevice *, const FramebufferDesc *, IFramebuffer **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, FramebufferDesc*, IFramebuffer**, void> CreateFramebuffer;

    [NativeTypeName("void (*)(struct IRenderDevice *, const BottomLevelASDesc *, IBottomLevelAS **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, BottomLevelASDesc*, IBottomLevelAS**, void> CreateBLAS;

    [NativeTypeName("void (*)(struct IRenderDevice *, const TopLevelASDesc *, ITopLevelAS **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, TopLevelASDesc*, ITopLevelAS**, void> CreateTLAS;

    [NativeTypeName("void (*)(struct IRenderDevice *, const ShaderBindingTableDesc *, IShaderBindingTable **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, ShaderBindingTableDesc*, IShaderBindingTable**, void> CreateSBT;

    [NativeTypeName("void (*)(struct IRenderDevice *, const PipelineResourceSignatureDesc *, IPipelineResourceSignature **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, PipelineResourceSignatureDesc*, IPipelineResourceSignature**, void> CreatePipelineResourceSignature;

    [NativeTypeName("void (*)(struct IRenderDevice *, const DeviceMemoryCreateInfo *, IDeviceMemory **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, DeviceMemoryCreateInfo*, IDeviceMemory**, void> CreateDeviceMemory;

    [NativeTypeName("void (*)(struct IRenderDevice *, const PipelineStateCacheCreateInfo *, IPipelineStateCache **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, PipelineStateCacheCreateInfo*, IPipelineStateCache**, void> CreatePipelineStateCache;

    [NativeTypeName("void (*)(struct IRenderDevice *, IDeviceContext **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, IDeviceContext**, void> CreateDeferredContext;

    [NativeTypeName("const RenderDeviceInfo *(*)(struct IRenderDevice *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, RenderDeviceInfo*> GetDeviceInfo;

    [NativeTypeName("const GraphicsAdapterInfo *(*)(struct IRenderDevice *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, GraphicsAdapterInfo*> GetAdapterInfo;

    [NativeTypeName("const TextureFormatInfo *(*)(struct IRenderDevice *, TEXTURE_FORMAT) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, ushort, TextureFormatInfo*> GetTextureFormatInfo;

    [NativeTypeName("const TextureFormatInfoExt *(*)(struct IRenderDevice *, TEXTURE_FORMAT) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, ushort, TextureFormatInfoExt*> GetTextureFormatInfoExt;

    [NativeTypeName("Bool (*)(struct IRenderDevice *, TEXTURE_FORMAT, RESOURCE_DIMENSION, Uint32, SparseTextureFormatInfo *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, ushort, byte, uint, SparseTextureFormatInfo*, byte> GetSparseTextureFormatInfo;

    [NativeTypeName("void (*)(struct IRenderDevice *, Bool) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, byte, void> ReleaseStaleResources;

    [NativeTypeName("void (*)(struct IRenderDevice *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, void> IdleGPU;

    [NativeTypeName("IEngineFactory *(*)(struct IRenderDevice *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, IEngineFactory*> GetEngineFactory;

    [NativeTypeName("IThreadPool *(*)(struct IRenderDevice *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IRenderDevice*, IThreadPool*> GetShaderCompilationThreadPool;
}
