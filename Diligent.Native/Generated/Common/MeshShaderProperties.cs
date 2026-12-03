namespace Diligent;

public partial struct MeshShaderProperties
{
    [NativeTypeName("Uint32")]
    public uint MaxThreadGroupCountX;

    [NativeTypeName("Uint32")]
    public uint MaxThreadGroupCountY;

    [NativeTypeName("Uint32")]
    public uint MaxThreadGroupCountZ;

    [NativeTypeName("Uint32")]
    public uint MaxThreadGroupTotalCount;
}
