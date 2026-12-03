namespace Diligent;

public unsafe partial struct SparseBufferMemoryBindInfo
{
    public IBuffer* pBuffer;

    [NativeTypeName("const SparseBufferMemoryBindRange *")]
    public SparseBufferMemoryBindRange* pRanges;

    [NativeTypeName("Uint32")]
    public uint NumRanges;
}
