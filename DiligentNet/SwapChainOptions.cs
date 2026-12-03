using Diligent;

namespace DiligentNet;

public sealed class SwapChainOptions
{
    /// <summary>0 = the size of the window.</summary>
    public uint Width { get; init; }

    /// <summary>0 = the size of the window.</summary>
    public uint Height { get; init; }

    /// <summary>null = Diligent's default (sRGB RGBA8).</summary>
    public _TEXTURE_FORMAT? ColorFormat { get; init; }

    /// <summary>null = Diligent's default (D32 float). TEX_FORMAT_UNKNOWN = no depth buffer.</summary>
    public _TEXTURE_FORMAT? DepthFormat { get; init; }

    /// <summary>null = Diligent's default (2).</summary>
    public uint? BufferCount { get; init; }
}
