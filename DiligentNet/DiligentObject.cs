using Diligent;

namespace DiligentNet;

/// <summary>
/// Base of every wrapped Diligent object. Diligent objects are reference counted: Dispose releases
/// the reference this wrapper holds. A finalizer releases it too if Dispose was forgotten, but
/// disposing explicitly (using) is the way to release GPU resources predictably.
/// </summary>
public abstract unsafe class DiligentObject : IDisposable
{
    private nint _handle;
    private readonly bool _owned;

    /// <param name="owned">True when this wrapper holds a reference that must be released.
    /// False for objects Diligent only lends (for example the swap chain's back buffer view).</param>
    private protected DiligentObject(nint handle, bool owned)
    {
        if (handle == 0) throw new ArgumentNullException(nameof(handle));
        _handle = handle;
        _owned = owned;
    }

    public bool IsDisposed => _handle == 0;

    internal nint Handle => _handle != 0 ? _handle : throw new ObjectDisposedException(GetType().Name);

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        var handle = Interlocked.Exchange(ref _handle, 0);
        if (handle != 0 && _owned)
        {
            // Every Diligent interface starts with the IObject methods, so Release can be called on any of them.
            var obj = (IObject*)handle;
            obj->pVtbl->Object.Release(obj);
        }
    }

    ~DiligentObject() => Dispose(disposing: false);
}
