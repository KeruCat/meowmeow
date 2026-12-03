namespace Diligent;

public partial struct QueryDataBinaryOcclusion
{
    [NativeTypeName("const enum QUERY_TYPE")]
    public QUERY_TYPE Type;

    [NativeTypeName("bool")]
    public byte AnySamplePassed;
}
