namespace Diligent;

public partial struct QueryDataTimestamp
{
    [NativeTypeName("const enum QUERY_TYPE")]
    public QUERY_TYPE Type;

    [NativeTypeName("Uint64")]
    public ulong Counter;

    [NativeTypeName("Uint64")]
    public ulong Frequency;
}
