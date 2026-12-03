using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct OptimizedClearValue
{
    [NativeTypeName("TEXTURE_FORMAT")]
    public ushort Format;

    [NativeTypeName("Float32[4]")]
    public _Color_e__FixedBuffer Color;

    public DepthStencilClearValue DepthStencil;

    [InlineArray(4)]
    public partial struct _Color_e__FixedBuffer
    {
        public float e0;
    }
}
