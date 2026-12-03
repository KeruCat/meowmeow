namespace DiligentNet;

/// <summary>A mapped texture. Valid until disposed (dispose exactly once, for example with 'using').</summary>
public readonly unsafe struct MappedTexture : IDisposable
{
    private readonly DeviceContext _context;
    private readonly Texture _texture;
    private readonly uint _mipLevel;
    private readonly uint _arraySlice;
    private readonly byte* _data;

    internal MappedTexture(DeviceContext context, Texture texture, uint mipLevel, uint arraySlice, byte* data, ulong rowStride)
    {
        _context = context;
        _texture = texture;
        _mipLevel = mipLevel;
        _arraySlice = arraySlice;
        _data = data;
        RowStride = rowStride;
    }

    /// <summary>Distance in bytes between the start of two rows.</summary>
    public ulong RowStride { get; }

    /// <summary>The bytes of one row. <paramref name="byteCount"/> is usually width * bytes per pixel.</summary>
    public ReadOnlySpan<byte> GetRow(uint row, int byteCount) =>
        new(_data + checked((nuint)(row * RowStride)), byteCount);

    public void Dispose() => _context.Unmap(_texture, _mipLevel, _arraySlice);
}
