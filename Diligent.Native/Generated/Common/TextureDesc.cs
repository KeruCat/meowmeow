using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Diligent;

public partial struct TextureDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("RESOURCE_DIMENSION")]
    public byte Type;

    [NativeTypeName("Uint32")]
    public uint Width;

    [NativeTypeName("Uint32")]
    public uint Height;

    [NativeTypeName("__AnonymousRecord_Texture_L95_C5")]
    public _Anonymous_e__Union Anonymous;

    [NativeTypeName("TEXTURE_FORMAT")]
    public ushort Format;

    [NativeTypeName("Uint32")]
    public uint MipLevels;

    [NativeTypeName("Uint32")]
    public uint SampleCount;

    [NativeTypeName("BIND_FLAGS")]
    public uint BindFlags;

    [NativeTypeName("USAGE")]
    public byte Usage;

    [NativeTypeName("CPU_ACCESS_FLAGS")]
    public byte CPUAccessFlags;

    [NativeTypeName("MISC_TEXTURE_FLAGS")]
    public byte MiscFlags;

    public OptimizedClearValue ClearValue;

    [NativeTypeName("Uint64")]
    public ulong ImmediateContextMask;

    [UnscopedRef]
    public ref uint ArraySize
    {
        get
        {
            return ref Anonymous.ArraySize;
        }
    }

    [UnscopedRef]
    public ref uint Depth
    {
        get
        {
            return ref Anonymous.Depth;
        }
    }

    [StructLayout(LayoutKind.Explicit)]
    public partial struct _Anonymous_e__Union
    {
        [FieldOffset(0)]
        [NativeTypeName("Uint32")]
        public uint ArraySize;

        [FieldOffset(0)]
        [NativeTypeName("Uint32")]
        public uint Depth;
    }
}
