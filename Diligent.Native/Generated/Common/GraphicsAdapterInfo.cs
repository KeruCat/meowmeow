using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct GraphicsAdapterInfo
{
    [NativeTypeName("Char[128]")]
    public _Description_e__FixedBuffer Description;

    [NativeTypeName("ADAPTER_TYPE")]
    public byte Type;

    [NativeTypeName("ADAPTER_VENDOR")]
    public byte Vendor;

    [NativeTypeName("Uint32")]
    public uint VendorId;

    [NativeTypeName("Uint32")]
    public uint DeviceId;

    [NativeTypeName("Uint32")]
    public uint NumOutputs;

    public AdapterMemoryInfo Memory;

    public RayTracingProperties RayTracing;

    public WaveOpProperties WaveOp;

    public BufferProperties Buffer;

    public TextureProperties Texture;

    public SamplerProperties Sampler;

    public MeshShaderProperties MeshShader;

    public ShadingRateProperties ShadingRate;

    public ComputeShaderProperties ComputeShader;

    public DrawCommandProperties DrawCommand;

    public SparseResourceProperties SparseResources;

    public DeviceFeatures Features;

    [NativeTypeName("CommandQueueInfo[16]")]
    public _Queues_e__FixedBuffer Queues;

    [NativeTypeName("Uint32")]
    public uint NumQueues;

    [InlineArray(128)]
    public partial struct _Description_e__FixedBuffer
    {
        public sbyte e0;
    }

    [InlineArray(16)]
    public partial struct _Queues_e__FixedBuffer
    {
        public CommandQueueInfo e0;
    }
}
