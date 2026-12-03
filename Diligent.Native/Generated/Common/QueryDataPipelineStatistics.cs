namespace Diligent;

public partial struct QueryDataPipelineStatistics
{
    [NativeTypeName("const enum QUERY_TYPE")]
    public QUERY_TYPE Type;

    [NativeTypeName("Uint64")]
    public ulong InputVertices;

    [NativeTypeName("Uint64")]
    public ulong InputPrimitives;

    [NativeTypeName("Uint64")]
    public ulong GSPrimitives;

    [NativeTypeName("Uint64")]
    public ulong ClippingInvocations;

    [NativeTypeName("Uint64")]
    public ulong ClippingPrimitives;

    [NativeTypeName("Uint64")]
    public ulong VSInvocations;

    [NativeTypeName("Uint64")]
    public ulong GSInvocations;

    [NativeTypeName("Uint64")]
    public ulong PSInvocations;

    [NativeTypeName("Uint64")]
    public ulong HSInvocations;

    [NativeTypeName("Uint64")]
    public ulong DSInvocations;

    [NativeTypeName("Uint64")]
    public ulong CSInvocations;
}
