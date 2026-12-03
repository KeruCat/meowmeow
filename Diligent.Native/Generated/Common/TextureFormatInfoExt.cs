namespace Diligent;

public partial struct TextureFormatInfoExt
{
    [NativeTypeName("struct TextureFormatInfo")]
    public TextureFormatInfo _TextureFormatInfo;

    [NativeTypeName("BIND_FLAGS")]
    public uint BindFlags;

    [NativeTypeName("RESOURCE_DIMENSION_SUPPORT")]
    public uint Dimensions;

    [NativeTypeName("SAMPLE_COUNT")]
    public byte SampleCounts;

    [NativeTypeName("bool")]
    public byte Filterable;
}
