namespace Diligent;

public partial struct DeviceFeatures
{
    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte SeparablePrograms;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte ShaderResourceQueries;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte WireframeFill;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte MultithreadedResourceCreation;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte ComputeShaders;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte GeometryShaders;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte Tessellation;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte MeshShaders;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte RayTracing;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte BindlessResources;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte OcclusionQueries;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte BinaryOcclusionQueries;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte TimestampQueries;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte PipelineStatisticsQueries;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte DurationQueries;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte DepthBiasClamp;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte DepthClamp;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte IndependentBlend;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte DualSourceBlend;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte MultiViewport;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte TextureCompressionBC;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte TextureCompressionETC2;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte VertexPipelineUAVWritesAndAtomics;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte PixelUAVWritesAndAtomics;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte TextureUAVExtendedFormats;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte ShaderFloat16;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte ResourceBuffer16BitAccess;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte UniformBuffer16BitAccess;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte ShaderInputOutput16;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte ShaderInt8;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte ResourceBuffer8BitAccess;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte UniformBuffer8BitAccess;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte ShaderResourceStaticArrays;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte ShaderResourceRuntimeArrays;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte WaveOp;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte InstanceDataStepRate;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte NativeFence;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte TileShaders;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte TransferQueueTimestampQueries;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte VariableRateShading;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte SparseResources;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte SubpassFramebufferFetch;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte TextureComponentSwizzle;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte TextureSubresourceViews;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte NativeMultiDraw;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte AsyncShaderCompilation;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte FormattedBuffers;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte SpecializationConstants;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte ShaderFloat64;

    [NativeTypeName("DEVICE_FEATURE_STATE")]
    public byte ShaderBarycentrics;
}
