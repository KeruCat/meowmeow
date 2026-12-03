using Diligent;

namespace DiligentNet;

public sealed class TextureDescription
{
    public string? Name { get; init; }
    public _RESOURCE_DIMENSION Dimension { get; init; } = _RESOURCE_DIMENSION.RESOURCE_DIM_TEX_2D;
    public uint Width { get; init; }
    public uint Height { get; init; }

    /// <summary>Array slices for 2D array textures, depth for 3D textures.</summary>
    public uint ArraySizeOrDepth { get; init; } = 1;

    public _TEXTURE_FORMAT Format { get; init; }
    public uint MipLevels { get; init; } = 1;
    public _BIND_FLAGS BindFlags { get; init; }
    public _USAGE Usage { get; init; } = _USAGE.USAGE_DEFAULT;
    public _CPU_ACCESS_FLAGS CpuAccess { get; init; }
}
