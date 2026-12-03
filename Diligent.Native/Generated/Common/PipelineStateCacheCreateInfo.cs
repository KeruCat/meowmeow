namespace Diligent;

public unsafe partial struct PipelineStateCacheCreateInfo
{
    public PipelineStateCacheDesc Desc;

    [NativeTypeName("const void *")]
    public void* pCacheData;

    [NativeTypeName("Uint32")]
    public uint CacheDataSize;
}
