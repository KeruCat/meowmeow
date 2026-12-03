namespace DiligentNet;

/// <summary>A view of a texture (render target, depth buffer, shader resource...). Not owned: do not dispose it.</summary>
public sealed class TextureView : DiligentObject
{
    // Keeps the object that owns the native view alive while this wrapper exists.
    private readonly object _owner;

    internal TextureView(nint handle, object owner) : base(handle, owned: false)
    {
        _owner = owner;
    }

    internal object Owner => _owner;
}
