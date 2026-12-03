using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct INTERFACE_ID
{
    [NativeTypeName("Uint32")]
    public uint Data1;

    [NativeTypeName("Uint16")]
    public ushort Data2;

    [NativeTypeName("Uint16")]
    public ushort Data3;

    [NativeTypeName("Uint8[8]")]
    public _Data4_e__FixedBuffer Data4;

    [InlineArray(8)]
    public partial struct _Data4_e__FixedBuffer
    {
        public byte e0;
    }
}
