namespace Diligent;

public unsafe partial struct EngineCreateInfo
{
    [NativeTypeName("Int32")]
    public int EngineAPIVersion;

    [NativeTypeName("Uint32")]
    public uint AdapterId;

    public Version GraphicsAPIVersion;

    [NativeTypeName("const ImmediateContextCreateInfo *")]
    public ImmediateContextCreateInfo* pImmediateContextInfo;

    [NativeTypeName("Uint32")]
    public uint NumImmediateContexts;

    [NativeTypeName("Uint32")]
    public uint NumDeferredContexts;

    public DeviceFeatures Features;

    [NativeTypeName("bool")]
    public byte EnableValidation;

    [NativeTypeName("VALIDATION_FLAGS")]
    public uint ValidationFlags;

    public IThreadPool* pAsyncShaderCompilationThreadPool;

    [NativeTypeName("Uint32")]
    public uint NumAsyncShaderCompilationThreads;

    [NativeTypeName("Uint32")]
    public uint Padding;

    [NativeTypeName("const OpenXRAttribs *")]
    public OpenXRAttribs* pXRAttribs;
}
