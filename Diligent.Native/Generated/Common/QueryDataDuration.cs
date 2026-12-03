namespace Diligent;

public partial struct QueryDataDuration
{
    [NativeTypeName("const enum QUERY_TYPE")]
    public QUERY_TYPE Type;

    [NativeTypeName("Uint64")]
    public ulong Duration;

    [NativeTypeName("Uint64")]
    public ulong Frequency;
}
