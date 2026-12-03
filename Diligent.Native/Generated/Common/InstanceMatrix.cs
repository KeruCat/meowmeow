using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct InstanceMatrix
{
    [NativeTypeName("float[3][4]")]
    public _data_e__FixedBuffer data;

    [InlineArray(3 * 4)]
    public partial struct _data_e__FixedBuffer
    {
        public float e0_0;
    }
}
