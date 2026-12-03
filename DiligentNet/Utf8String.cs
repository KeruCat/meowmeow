using System.Runtime.InteropServices;

namespace DiligentNet;

/// <summary>A null-terminated UTF-8 copy of a string, as Diligent's const char* parameters need.</summary>
internal sealed unsafe class Utf8String : IDisposable
{
    public sbyte* Pointer { get; private set; }

    public Utf8String(string? value)
    {
        Pointer = value is null ? null : (sbyte*)Marshal.StringToCoTaskMemUTF8(value);
    }

    public void Dispose()
    {
        if (Pointer != null)
        {
            Marshal.FreeCoTaskMem((nint)Pointer);
            Pointer = null;
        }
    }
}
