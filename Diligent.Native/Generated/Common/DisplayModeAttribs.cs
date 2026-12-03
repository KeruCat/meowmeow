namespace Diligent;

public partial struct DisplayModeAttribs
{
    [NativeTypeName("Uint32")]
    public uint Width;

    [NativeTypeName("Uint32")]
    public uint Height;

    [NativeTypeName("TEXTURE_FORMAT")]
    public ushort Format;

    [NativeTypeName("Uint32")]
    public uint RefreshRateNumerator;

    [NativeTypeName("Uint32")]
    public uint RefreshRateDenominator;

    [NativeTypeName("enum SCALING_MODE")]
    public SCALING_MODE Scaling;

    [NativeTypeName("enum SCANLINE_ORDER")]
    public SCANLINE_ORDER ScanlineOrder;
}
