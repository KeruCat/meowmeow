namespace Diligent;

public partial struct SamplerProperties
{
    [NativeTypeName("bool")]
    public byte BorderSamplingModeSupported;

    [NativeTypeName("Uint8")]
    public byte MaxAnisotropy;

    [NativeTypeName("bool")]
    public byte LODBiasSupported;
}
