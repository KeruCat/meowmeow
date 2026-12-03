namespace Diligent;

public partial struct DrawMeshAttribsMtl
{
    [NativeTypeName("Uint32")]
    public uint ObjectThreadGroupSizeX;

    [NativeTypeName("Uint32")]
    public uint ObjectThreadGroupSizeY;

    [NativeTypeName("Uint32")]
    public uint ObjectThreadGroupSizeZ;

    [NativeTypeName("Uint32")]
    public uint MeshThreadGroupSizeX;

    [NativeTypeName("Uint32")]
    public uint MeshThreadGroupSizeY;

    [NativeTypeName("Uint32")]
    public uint MeshThreadGroupSizeZ;
}
