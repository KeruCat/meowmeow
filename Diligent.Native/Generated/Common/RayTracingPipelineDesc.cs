namespace Diligent;

public partial struct RayTracingPipelineDesc
{
    [NativeTypeName("Uint16")]
    public ushort ShaderRecordSize;

    [NativeTypeName("Uint8")]
    public byte MaxRecursionDepth;
}
