using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct SparseTextureProperties
{
    [NativeTypeName("Uint64")]
    public ulong AddressSpaceSize;

    [NativeTypeName("Uint64")]
    public ulong MipTailOffset;

    [NativeTypeName("Uint64")]
    public ulong MipTailStride;

    [NativeTypeName("Uint64")]
    public ulong MipTailSize;

    [NativeTypeName("Uint32")]
    public uint FirstMipInTail;

    [NativeTypeName("Uint32[3]")]
    public _TileSize_e__FixedBuffer TileSize;

    [NativeTypeName("Uint32")]
    public uint BlockSize;

    [NativeTypeName("SPARSE_TEXTURE_FLAGS")]
    public byte Flags;

    [InlineArray(3)]
    public partial struct _TileSize_e__FixedBuffer
    {
        public uint e0;
    }
}
