namespace Diligent;

public unsafe partial struct SparseTextureMemoryBindInfo
{
    public ITexture* pTexture;

    [NativeTypeName("const SparseTextureMemoryBindRange *")]
    public SparseTextureMemoryBindRange* pRanges;

    [NativeTypeName("Uint32")]
    public uint NumRanges;
}
