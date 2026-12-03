namespace Diligent;

public partial struct WaveOpProperties
{
    [NativeTypeName("Uint32")]
    public uint MinSize;

    [NativeTypeName("Uint32")]
    public uint MaxSize;

    [NativeTypeName("SHADER_TYPE")]
    public uint SupportedStages;

    [NativeTypeName("WAVE_FEATURE")]
    public uint Features;
}
