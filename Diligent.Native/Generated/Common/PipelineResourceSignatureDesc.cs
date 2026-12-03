namespace Diligent;

public unsafe partial struct PipelineResourceSignatureDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    [NativeTypeName("const PipelineResourceDesc *")]
    public PipelineResourceDesc* Resources;

    [NativeTypeName("Uint32")]
    public uint NumResources;

    [NativeTypeName("const ImmutableSamplerDesc *")]
    public ImmutableSamplerDesc* ImmutableSamplers;

    [NativeTypeName("Uint32")]
    public uint NumImmutableSamplers;

    [NativeTypeName("Uint8")]
    public byte BindingIndex;

    [NativeTypeName("bool")]
    public byte UseCombinedTextureSamplers;

    [NativeTypeName("const Char *")]
    public sbyte* CombinedSamplerSuffix;

    [NativeTypeName("Uint32")]
    public uint SRBAllocationGranularity;
}
