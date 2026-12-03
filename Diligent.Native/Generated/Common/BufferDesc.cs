namespace Diligent;

public partial struct BufferDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("Uint64")]
    public ulong Size;

    [NativeTypeName("BIND_FLAGS")]
    public uint BindFlags;

    [NativeTypeName("USAGE")]
    public byte Usage;

    [NativeTypeName("CPU_ACCESS_FLAGS")]
    public byte CPUAccessFlags;

    [NativeTypeName("BUFFER_MODE")]
    public byte Mode;

    [NativeTypeName("MISC_BUFFER_FLAGS")]
    public byte MiscFlags;

    [NativeTypeName("Uint32")]
    public uint ElementByteStride;

    [NativeTypeName("Uint64")]
    public ulong ImmediateContextMask;
}
