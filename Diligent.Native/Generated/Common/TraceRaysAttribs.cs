namespace Diligent;

public unsafe partial struct TraceRaysAttribs
{
    [NativeTypeName("const IShaderBindingTable *")]
    public IShaderBindingTable* pSBT;

    [NativeTypeName("Uint32")]
    public uint DimensionX;

    [NativeTypeName("Uint32")]
    public uint DimensionY;

    [NativeTypeName("Uint32")]
    public uint DimensionZ;
}
