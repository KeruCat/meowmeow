namespace Diligent;

public partial struct RayTracingProperties
{
    [NativeTypeName("Uint32")]
    public uint MaxRecursionDepth;

    [NativeTypeName("Uint32")]
    public uint ShaderGroupHandleSize;

    [NativeTypeName("Uint32")]
    public uint MaxShaderRecordStride;

    [NativeTypeName("Uint32")]
    public uint ShaderGroupBaseAlignment;

    [NativeTypeName("Uint32")]
    public uint MaxRayGenThreads;

    [NativeTypeName("Uint32")]
    public uint MaxInstancesPerTLAS;

    [NativeTypeName("Uint32")]
    public uint MaxPrimitivesPerBLAS;

    [NativeTypeName("Uint32")]
    public uint MaxGeometriesPerBLAS;

    [NativeTypeName("Uint32")]
    public uint VertexBufferAlignment;

    [NativeTypeName("Uint32")]
    public uint IndexBufferAlignment;

    [NativeTypeName("Uint32")]
    public uint TransformBufferAlignment;

    [NativeTypeName("Uint32")]
    public uint BoxBufferAlignment;

    [NativeTypeName("Uint32")]
    public uint ScratchBufferAlignment;

    [NativeTypeName("Uint32")]
    public uint InstanceBufferAlignment;

    [NativeTypeName("RAY_TRACING_CAP_FLAGS")]
    public byte CapFlags;
}
