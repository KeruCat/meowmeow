namespace Diligent;

public unsafe partial struct BindSparseResourceMemoryAttribs
{
    [NativeTypeName("const SparseBufferMemoryBindInfo *")]
    public SparseBufferMemoryBindInfo* pBufferBinds;

    [NativeTypeName("Uint32")]
    public uint NumBufferBinds;

    [NativeTypeName("const SparseTextureMemoryBindInfo *")]
    public SparseTextureMemoryBindInfo* pTextureBinds;

    [NativeTypeName("Uint32")]
    public uint NumTextureBinds;

    public IFence** ppWaitFences;

    [NativeTypeName("const Uint64 *")]
    public ulong* pWaitFenceValues;

    [NativeTypeName("Uint32")]
    public uint NumWaitFences;

    public IFence** ppSignalFences;

    [NativeTypeName("const Uint64 *")]
    public ulong* pSignalFenceValues;

    [NativeTypeName("Uint32")]
    public uint NumSignalFences;
}
