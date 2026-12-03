#if !WINDOWS && !ANDROID
namespace Diligent;

public unsafe partial struct LinuxNativeWindow
{
    [NativeTypeName("Uint32")]
    public uint WindowId;

    public void* pDisplay;

    public void* pXCBConnection;

    public void* pWaylandSurface;
}
#endif
