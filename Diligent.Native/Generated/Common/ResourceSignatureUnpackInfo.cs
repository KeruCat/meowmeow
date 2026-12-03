namespace Diligent;

public unsafe partial struct ResourceSignatureUnpackInfo
{
    [NativeTypeName("struct IRenderDevice *")]
    public IRenderDevice* pDevice;

    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("Uint32")]
    public uint SRBAllocationGranularity;
}
