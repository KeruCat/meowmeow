using Diligent;

namespace DiligentNet;

public sealed unsafe class Texture : DiligentObject
{
    internal Texture(nint handle, uint width, uint height) : base(handle, owned: true)
    {
        Width = width;
        Height = height;
    }

    public uint Width { get; }
    public uint Height { get; }

    /// <summary>The view Diligent created together with the texture. It lives as long as the texture does.</summary>
    public TextureView GetDefaultView(_TEXTURE_VIEW_TYPE type)
    {
        var texture = (ITexture*)Handle;
        var view = texture->pVtbl->Texture.GetDefaultView(texture, (byte)type);
        if (view == null)
            throw DiligentException.Failed($"The texture has no default view of type {type}.");

        return new TextureView((nint)view, owner: this);
    }
}
