using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct TilePipelineDesc
{
    [NativeTypeName("Uint8")]
    public byte NumRenderTargets;

    [NativeTypeName("Uint8")]
    public byte SampleCount;

    [NativeTypeName("TEXTURE_FORMAT[8]")]
    public _RTVFormats_e__FixedBuffer RTVFormats;

    [InlineArray(8)]
    public partial struct _RTVFormats_e__FixedBuffer
    {
        public ushort e0;
    }
}
