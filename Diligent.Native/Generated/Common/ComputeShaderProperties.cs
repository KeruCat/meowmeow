namespace Diligent;

public partial struct ComputeShaderProperties
{
    [NativeTypeName("Uint32")]
    public uint SharedMemorySize;

    [NativeTypeName("Uint32")]
    public uint MaxThreadGroupInvocations;

    [NativeTypeName("Uint32")]
    public uint MaxThreadGroupSizeX;

    [NativeTypeName("Uint32")]
    public uint MaxThreadGroupSizeY;

    [NativeTypeName("Uint32")]
    public uint MaxThreadGroupSizeZ;

    [NativeTypeName("Uint32")]
    public uint MaxThreadGroupCountX;

    [NativeTypeName("Uint32")]
    public uint MaxThreadGroupCountY;

    [NativeTypeName("Uint32")]
    public uint MaxThreadGroupCountZ;
}
