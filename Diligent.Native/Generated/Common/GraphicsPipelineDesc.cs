using System.Runtime.CompilerServices;

namespace Diligent;

public unsafe partial struct GraphicsPipelineDesc
{
    public BlendStateDesc BlendDesc;

    [NativeTypeName("Uint32")]
    public uint SampleMask;

    public RasterizerStateDesc RasterizerDesc;

    public DepthStencilStateDesc DepthStencilDesc;

    public InputLayoutDesc InputLayout;

    [NativeTypeName("PRIMITIVE_TOPOLOGY")]
    public byte PrimitiveTopology;

    [NativeTypeName("Uint8")]
    public byte NumViewports;

    [NativeTypeName("Uint8")]
    public byte NumRenderTargets;

    [NativeTypeName("Uint8")]
    public byte SubpassIndex;

    [NativeTypeName("PIPELINE_SHADING_RATE_FLAGS")]
    public byte ShadingRateFlags;

    [NativeTypeName("TEXTURE_FORMAT[8]")]
    public _RTVFormats_e__FixedBuffer RTVFormats;

    [NativeTypeName("TEXTURE_FORMAT")]
    public ushort DSVFormat;

    [NativeTypeName("bool")]
    public byte ReadOnlyDSV;

    public SampleDesc SmplDesc;

    public IRenderPass* pRenderPass;

    [NativeTypeName("Uint32")]
    public uint NodeMask;

    [InlineArray(8)]
    public partial struct _RTVFormats_e__FixedBuffer
    {
        public ushort e0;
    }
}
