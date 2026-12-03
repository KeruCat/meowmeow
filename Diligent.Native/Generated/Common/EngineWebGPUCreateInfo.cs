using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct EngineWebGPUCreateInfo
{
    [NativeTypeName("struct EngineCreateInfo")]
    public EngineCreateInfo _EngineCreateInfo;

    [NativeTypeName("Uint32")]
    public uint UploadHeapPageSize;

    [NativeTypeName("Uint32")]
    public uint DynamicHeapSize;

    [NativeTypeName("Uint32")]
    public uint DynamicHeapPageSize;

    [NativeTypeName("Uint32[6]")]
    public _QueryPoolSizes_e__FixedBuffer QueryPoolSizes;

    [InlineArray(6)]
    public partial struct _QueryPoolSizes_e__FixedBuffer
    {
        public uint e0;
    }
}
