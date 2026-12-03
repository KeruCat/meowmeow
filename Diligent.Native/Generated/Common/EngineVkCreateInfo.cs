using System.Runtime.CompilerServices;

namespace Diligent;

public unsafe partial struct EngineVkCreateInfo
{
    [NativeTypeName("struct EngineCreateInfo")]
    public EngineCreateInfo _EngineCreateInfo;

    public DeviceFeaturesVk FeaturesVk;

    [NativeTypeName("Uint32")]
    public uint InstanceLayerCount;

    [NativeTypeName("const Char *const *")]
    public sbyte** ppInstanceLayerNames;

    [NativeTypeName("Uint32")]
    public uint InstanceExtensionCount;

    [NativeTypeName("const Char *const *")]
    public sbyte** ppInstanceExtensionNames;

    [NativeTypeName("Uint32")]
    public uint DeviceExtensionCount;

    [NativeTypeName("const Char *const *")]
    public sbyte** ppDeviceExtensionNames;

    public void* pDeviceExtensionFeatures;

    public void* pVkAllocator;

    [NativeTypeName("Uint32")]
    public uint IgnoreDebugMessageCount;

    [NativeTypeName("const Char *const *")]
    public sbyte** ppIgnoreDebugMessageNames;

    public VulkanDescriptorPoolSize MainDescriptorPoolSize;

    public VulkanDescriptorPoolSize DynamicDescriptorPoolSize;

    [NativeTypeName("Uint32")]
    public uint DeviceLocalMemoryPageSize;

    [NativeTypeName("Uint32")]
    public uint HostVisibleMemoryPageSize;

    [NativeTypeName("Uint32")]
    public uint DeviceLocalMemoryReserveSize;

    [NativeTypeName("Uint32")]
    public uint HostVisibleMemoryReserveSize;

    [NativeTypeName("Uint32")]
    public uint UploadHeapPageSize;

    [NativeTypeName("Uint32")]
    public uint DynamicHeapSize;

    [NativeTypeName("Uint32")]
    public uint DynamicHeapPageSize;

    [NativeTypeName("Uint32[6]")]
    public _QueryPoolSizes_e__FixedBuffer QueryPoolSizes;

    [NativeTypeName("const Char *")]
    public sbyte* pDxCompilerPath;

    [InlineArray(6)]
    public partial struct _QueryPoolSizes_e__FixedBuffer
    {
        public uint e0;
    }
}
