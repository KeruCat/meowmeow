using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct DeviceContextStats
{
    [NativeTypeName("Uint32[42]")]
    public _PrimitiveCounts_e__FixedBuffer PrimitiveCounts;

    public DeviceContextCommandCounters CommandCounters;

    [InlineArray(42)]
    public partial struct _PrimitiveCounts_e__FixedBuffer
    {
        public uint e0;
    }
}
