namespace Diligent;

public partial struct BufferViewDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("BUFFER_VIEW_TYPE")]
    public byte ViewType;

    [NativeTypeName("struct BufferFormat")]
    public BufferFormat Format;

    [NativeTypeName("Uint64")]
    public ulong ByteOffset;

    [NativeTypeName("Uint64")]
    public ulong ByteWidth;
}
