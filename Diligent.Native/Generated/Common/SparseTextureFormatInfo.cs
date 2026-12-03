using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct SparseTextureFormatInfo
{
    [NativeTypeName("BIND_FLAGS")]
    public uint BindFlags;

    [NativeTypeName("Uint32[3]")]
    public _TileSize_e__FixedBuffer TileSize;

    [NativeTypeName("SPARSE_TEXTURE_FLAGS")]
    public byte Flags;

    [InlineArray(3)]
    public partial struct _TileSize_e__FixedBuffer
    {
        public uint e0;
    }
}
