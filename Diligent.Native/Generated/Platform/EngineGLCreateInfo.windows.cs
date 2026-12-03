#if WINDOWS
namespace Diligent;

public partial struct EngineGLCreateInfo
{
    [NativeTypeName("struct EngineCreateInfo")]
    public EngineCreateInfo _EngineCreateInfo;

    [NativeTypeName("NativeWindow")]
    public Win32NativeWindow Window;

    [NativeTypeName("bool")]
    public byte ZeroToOneNDZ;

    [NativeTypeName("ADAPTER_TYPE")]
    public byte PreferredAdapterType;
}
#endif
