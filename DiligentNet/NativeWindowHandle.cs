using Diligent;

namespace DiligentNet;

/// <summary>
/// Handle of the native window a swap chain draws into. Create it with the method for your window system;
/// the same code compiles on every platform and picking a handle of the wrong platform throws.
/// </summary>
public readonly unsafe struct NativeWindowHandle
{
    private enum Kind { None, Win32, X11, Xcb, Wayland, Android }

    private readonly Kind _kind;
    private readonly nint _first;     // HWND, Display*, xcb_connection_t*, wl_display* or ANativeWindow*
    private readonly nint _second;    // wl_surface*
    private readonly uint _windowId;  // X11 window

    private NativeWindowHandle(Kind kind, nint first, nint second, uint windowId)
    {
        _kind = kind;
        _first = first;
        _second = second;
        _windowId = windowId;
    }

    /// <summary>Windows: the HWND.</summary>
    public static NativeWindowHandle FromWin32(nint hwnd) => new(Kind.Win32, hwnd, 0, 0);

    /// <summary>Linux with Xlib: the Display* and the X11 window id.</summary>
    public static NativeWindowHandle FromX11(nint display, uint window) => new(Kind.X11, display, 0, window);

    /// <summary>Linux with XCB: the xcb_connection_t* and the X11 window id.</summary>
    public static NativeWindowHandle FromXcb(nint connection, uint window) => new(Kind.Xcb, connection, 0, window);

    /// <summary>Linux with Wayland: the wl_display* and the wl_surface*.</summary>
    public static NativeWindowHandle FromWayland(nint display, nint surface) => new(Kind.Wayland, display, surface, 0);

    /// <summary>Android: the ANativeWindow* of a Surface.</summary>
    public static NativeWindowHandle FromAndroid(nint nativeWindow) => new(Kind.Android, nativeWindow, 0, 0);

#if WINDOWS
    internal Win32NativeWindow ToNative()
    {
        Require(Kind.Win32);
        return new Win32NativeWindow { hWnd = (void*)_first };
    }
#elif ANDROID
    internal AndroidNativeWindow ToNative()
    {
        Require(Kind.Android);
        return new AndroidNativeWindow { pAWindow = (void*)_first };
    }
#else
    internal LinuxNativeWindow ToNative()
    {
        switch (_kind)
        {
            case Kind.X11:
                return new LinuxNativeWindow { WindowId = _windowId, pDisplay = (void*)_first };
            case Kind.Xcb:
                return new LinuxNativeWindow { WindowId = _windowId, pXCBConnection = (void*)_first };
            case Kind.Wayland:
                return new LinuxNativeWindow { pDisplay = (void*)_first, pWaylandSurface = (void*)_second };
            default:
                Require(Kind.X11);
                throw new InvalidOperationException();
        }
    }
#endif

    private void Require(Kind expected)
    {
        if (_kind != expected)
            throw new PlatformNotSupportedException(
                $"The window handle is for '{_kind}', but this build of DiligentNet needs a handle for '{expected}'.");
    }
}
