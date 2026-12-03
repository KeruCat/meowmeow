using System.Runtime.CompilerServices;

namespace Diligent;

public unsafe partial struct EngineD3D12CreateInfo
{
    [NativeTypeName("struct EngineCreateInfo")]
    public EngineCreateInfo _EngineCreateInfo;

    [NativeTypeName("const Char *")]
    public sbyte* D3D12DllName;

    [NativeTypeName("D3D12_VALIDATION_FLAGS")]
    public uint D3D12ValidationFlags;

    [NativeTypeName("Uint32[4]")]
    public _CPUDescriptorHeapAllocationSize_e__FixedBuffer CPUDescriptorHeapAllocationSize;

    [NativeTypeName("Uint32[2]")]
    public _GPUDescriptorHeapSize_e__FixedBuffer GPUDescriptorHeapSize;

    [NativeTypeName("Uint32[2]")]
    public _GPUDescriptorHeapDynamicSize_e__FixedBuffer GPUDescriptorHeapDynamicSize;

    [NativeTypeName("Uint32[2]")]
    public _DynamicDescriptorAllocationChunkSize_e__FixedBuffer DynamicDescriptorAllocationChunkSize;

    [NativeTypeName("Uint32")]
    public uint DynamicHeapPageSize;

    [NativeTypeName("Uint32")]
    public uint NumDynamicHeapPagesToReserve;

    [NativeTypeName("Uint32[6]")]
    public _QueryPoolSizes_e__FixedBuffer QueryPoolSizes;

    [NativeTypeName("const Char *")]
    public sbyte* pDxCompilerPath;

    [InlineArray(4)]
    public partial struct _CPUDescriptorHeapAllocationSize_e__FixedBuffer
    {
        public uint e0;
    }

    [InlineArray(2)]
    public partial struct _GPUDescriptorHeapSize_e__FixedBuffer
    {
        public uint e0;
    }

    [InlineArray(2)]
    public partial struct _GPUDescriptorHeapDynamicSize_e__FixedBuffer
    {
        public uint e0;
    }

    [InlineArray(2)]
    public partial struct _DynamicDescriptorAllocationChunkSize_e__FixedBuffer
    {
        public uint e0;
    }

    [InlineArray(6)]
    public partial struct _QueryPoolSizes_e__FixedBuffer
    {
        public uint e0;
    }
}
