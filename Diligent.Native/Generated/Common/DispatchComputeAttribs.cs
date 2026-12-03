namespace Diligent;

public partial struct DispatchComputeAttribs
{
    [NativeTypeName("Uint32")]
    public uint ThreadGroupCountX;

    [NativeTypeName("Uint32")]
    public uint ThreadGroupCountY;

    [NativeTypeName("Uint32")]
    public uint ThreadGroupCountZ;

    [NativeTypeName("Uint32")]
    public uint MtlThreadGroupSizeX;

    [NativeTypeName("Uint32")]
    public uint MtlThreadGroupSizeY;

    [NativeTypeName("Uint32")]
    public uint MtlThreadGroupSizeZ;
}
