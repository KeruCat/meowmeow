using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Diligent;

public partial struct TextureViewDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("TEXTURE_VIEW_TYPE")]
    public byte ViewType;

    [NativeTypeName("RESOURCE_DIMENSION")]
    public byte TextureDim;

    [NativeTypeName("TEXTURE_FORMAT")]
    public ushort Format;

    [NativeTypeName("Uint32")]
    public uint MostDetailedMip;

    [NativeTypeName("Uint32")]
    public uint NumMipLevels;

    [NativeTypeName("__AnonymousRecord_TextureView_L257_C5")]
    public _Anonymous1_e__Union Anonymous1;

    [NativeTypeName("__AnonymousRecord_TextureView_L270_C5")]
    public _Anonymous2_e__Union Anonymous2;

    [NativeTypeName("UAV_ACCESS_FLAG")]
    public byte AccessFlags;

    [NativeTypeName("TEXTURE_VIEW_FLAGS")]
    public byte Flags;

    public TextureComponentMapping Swizzle;

    [UnscopedRef]
    public ref uint FirstArraySlice
    {
        get
        {
            return ref Anonymous1.FirstArraySlice;
        }
    }

    [UnscopedRef]
    public ref uint FirstDepthSlice
    {
        get
        {
            return ref Anonymous1.FirstDepthSlice;
        }
    }

    [UnscopedRef]
    public ref uint NumArraySlices
    {
        get
        {
            return ref Anonymous2.NumArraySlices;
        }
    }

    [UnscopedRef]
    public ref uint NumDepthSlices
    {
        get
        {
            return ref Anonymous2.NumDepthSlices;
        }
    }

    [StructLayout(LayoutKind.Explicit)]
    public partial struct _Anonymous1_e__Union
    {
        [FieldOffset(0)]
        [NativeTypeName("Uint32")]
        public uint FirstArraySlice;

        [FieldOffset(0)]
        [NativeTypeName("Uint32")]
        public uint FirstDepthSlice;
    }

    [StructLayout(LayoutKind.Explicit)]
    public partial struct _Anonymous2_e__Union
    {
        [FieldOffset(0)]
        [NativeTypeName("Uint32")]
        public uint NumArraySlices;

        [FieldOffset(0)]
        [NativeTypeName("Uint32")]
        public uint NumDepthSlices;
    }
}
