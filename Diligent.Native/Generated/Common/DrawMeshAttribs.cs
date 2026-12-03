namespace Diligent;

public unsafe partial struct DrawMeshAttribs
{
    [NativeTypeName("Uint32")]
    public uint ThreadGroupCountX;

    [NativeTypeName("Uint32")]
    public uint ThreadGroupCountY;

    [NativeTypeName("Uint32")]
    public uint ThreadGroupCountZ;

    [NativeTypeName("DRAW_FLAGS")]
    public byte Flags;

    [NativeTypeName("const DrawMeshAttribsMtl *")]
    public DrawMeshAttribsMtl* pMtlAttribs;
}
