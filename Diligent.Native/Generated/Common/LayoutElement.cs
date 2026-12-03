namespace Diligent;

public unsafe partial struct LayoutElement
{
    [NativeTypeName("const Char *")]
    public sbyte* HLSLSemantic;

    [NativeTypeName("Uint32")]
    public uint InputIndex;

    [NativeTypeName("Uint32")]
    public uint BufferSlot;

    [NativeTypeName("Uint32")]
    public uint NumComponents;

    [NativeTypeName("VALUE_TYPE")]
    public byte ValueType;

    [NativeTypeName("bool")]
    public byte IsNormalized;

    [NativeTypeName("Uint32")]
    public uint RelativeOffset;

    [NativeTypeName("Uint32")]
    public uint Stride;

    [NativeTypeName("INPUT_ELEMENT_FREQUENCY")]
    public byte Frequency;

    [NativeTypeName("Uint32")]
    public uint InstanceDataStepRate;
}
