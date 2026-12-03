using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct ShadingRateProperties
{
    [NativeTypeName("ShadingRateMode[9]")]
    public _ShadingRates_e__FixedBuffer ShadingRates;

    [NativeTypeName("Uint8")]
    public byte NumShadingRates;

    [NativeTypeName("SHADING_RATE_CAP_FLAGS")]
    public ushort CapFlags;

    [NativeTypeName("SHADING_RATE_COMBINER")]
    public byte Combiners;

    [NativeTypeName("SHADING_RATE_FORMAT")]
    public byte Format;

    [NativeTypeName("SHADING_RATE_TEXTURE_ACCESS")]
    public byte ShadingRateTextureAccess;

    [NativeTypeName("BIND_FLAGS")]
    public uint BindFlags;

    [NativeTypeName("Uint32[2]")]
    public _MinTileSize_e__FixedBuffer MinTileSize;

    [NativeTypeName("Uint32[2]")]
    public _MaxTileSize_e__FixedBuffer MaxTileSize;

    [NativeTypeName("Uint32")]
    public uint MaxSabsampledArraySlices;

    [InlineArray(9)]
    public partial struct _ShadingRates_e__FixedBuffer
    {
        public ShadingRateMode e0;
    }

    [InlineArray(2)]
    public partial struct _MinTileSize_e__FixedBuffer
    {
        public uint e0;
    }

    [InlineArray(2)]
    public partial struct _MaxTileSize_e__FixedBuffer
    {
        public uint e0;
    }
}
