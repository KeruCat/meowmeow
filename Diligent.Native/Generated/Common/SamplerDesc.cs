using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct SamplerDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("FILTER_TYPE")]
    public byte MinFilter;

    [NativeTypeName("FILTER_TYPE")]
    public byte MagFilter;

    [NativeTypeName("FILTER_TYPE")]
    public byte MipFilter;

    [NativeTypeName("TEXTURE_ADDRESS_MODE")]
    public byte AddressU;

    [NativeTypeName("TEXTURE_ADDRESS_MODE")]
    public byte AddressV;

    [NativeTypeName("TEXTURE_ADDRESS_MODE")]
    public byte AddressW;

    [NativeTypeName("SAMPLER_FLAGS")]
    public byte Flags;

    [NativeTypeName("bool")]
    public byte UnnormalizedCoords;

    [NativeTypeName("Float32")]
    public float MipLODBias;

    [NativeTypeName("Uint32")]
    public uint MaxAnisotropy;

    [NativeTypeName("COMPARISON_FUNCTION")]
    public byte ComparisonFunc;

    [NativeTypeName("Float32[4]")]
    public _BorderColor_e__FixedBuffer BorderColor;

    public float MinLOD;

    public float MaxLOD;

    [InlineArray(4)]
    public partial struct _BorderColor_e__FixedBuffer
    {
        public float e0;
    }
}
