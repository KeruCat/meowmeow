using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct TextureFormatInfo
{
    [NativeTypeName("struct TextureFormatAttribs")]
    public TextureFormatAttribs _TextureFormatAttribs;

    [NativeTypeName("bool")]
    public byte Supported;

    [NativeTypeName("Bool[7]")]
    public _Padding_e__FixedBuffer Padding;

    [InlineArray(7)]
    public partial struct _Padding_e__FixedBuffer
    {
        public bool e0;
    }
}
