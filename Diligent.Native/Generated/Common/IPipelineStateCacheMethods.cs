namespace Diligent;

public unsafe partial struct IPipelineStateCacheMethods
{
    [NativeTypeName("void (*)(struct IPipelineStateCache *, IDataBlob **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineStateCache*, IDataBlob**, void> GetData;
}
