namespace Diligent;

public partial struct BufferFormat
{
    [NativeTypeName("VALUE_TYPE")]
    public byte ValueType;

    [NativeTypeName("Uint8")]
    public byte NumComponents;

    [NativeTypeName("bool")]
    public byte IsNormalized;
}
