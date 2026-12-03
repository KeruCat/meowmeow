using System.Runtime.CompilerServices;

namespace Diligent;

public unsafe partial struct EngineMtlCreateInfo
{
    [NativeTypeName("struct EngineCreateInfo")]
    public EngineCreateInfo _EngineCreateInfo;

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
