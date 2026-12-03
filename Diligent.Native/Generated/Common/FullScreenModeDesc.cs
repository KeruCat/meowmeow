namespace Diligent;

public partial struct FullScreenModeDesc
{
    [NativeTypeName("bool")]
    public byte Fullscreen;

    [NativeTypeName("Uint32")]
    public uint RefreshRateNumerator;

    [NativeTypeName("Uint32")]
    public uint RefreshRateDenominator;

    [NativeTypeName("enum SCALING_MODE")]
    public SCALING_MODE Scaling;

    [NativeTypeName("enum SCANLINE_ORDER")]
    public SCANLINE_ORDER ScanlineOrder;
}
