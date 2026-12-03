namespace Diligent;

public unsafe partial struct BLASBoundingBoxDesc
{
    [NativeTypeName("const Char *")]
    public sbyte* GeometryName;

    [NativeTypeName("Uint32")]
    public uint MaxBoxCount;
}
