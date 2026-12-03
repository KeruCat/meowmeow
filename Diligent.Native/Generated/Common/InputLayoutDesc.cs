namespace Diligent;

public unsafe partial struct InputLayoutDesc
{
    [NativeTypeName("const LayoutElement *")]
    public LayoutElement* LayoutElements;

    [NativeTypeName("Uint32")]
    public uint NumElements;
}
