namespace Diligent;

public partial struct RenderDeviceInfo
{
    [NativeTypeName("enum RENDER_DEVICE_TYPE")]
    public RENDER_DEVICE_TYPE Type;

    public Version APIVersion;

    public DeviceFeatures Features;

    public NDCAttribs NDC;

    public RenderDeviceShaderVersionInfo MaxShaderVersion;
}
