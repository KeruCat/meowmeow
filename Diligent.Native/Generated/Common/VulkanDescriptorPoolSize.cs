namespace Diligent;

public partial struct VulkanDescriptorPoolSize
{
    [NativeTypeName("Uint32")]
    public uint MaxDescriptorSets;

    [NativeTypeName("Uint32")]
    public uint NumSeparateSamplerDescriptors;

    [NativeTypeName("Uint32")]
    public uint NumCombinedSamplerDescriptors;

    [NativeTypeName("Uint32")]
    public uint NumSampledImageDescriptors;

    [NativeTypeName("Uint32")]
    public uint NumStorageImageDescriptors;

    [NativeTypeName("Uint32")]
    public uint NumUniformBufferDescriptors;

    [NativeTypeName("Uint32")]
    public uint NumStorageBufferDescriptors;

    [NativeTypeName("Uint32")]
    public uint NumUniformTexelBufferDescriptors;

    [NativeTypeName("Uint32")]
    public uint NumStorageTexelBufferDescriptors;

    [NativeTypeName("Uint32")]
    public uint NumInputAttachmentDescriptors;

    [NativeTypeName("Uint32")]
    public uint NumAccelStructDescriptors;
}
