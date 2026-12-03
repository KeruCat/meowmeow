namespace Diligent;

public partial struct QueryDataOcclusion
{
    [NativeTypeName("const enum QUERY_TYPE")]
    public QUERY_TYPE Type;

    [NativeTypeName("Uint64")]
    public ulong NumSamples;
}
