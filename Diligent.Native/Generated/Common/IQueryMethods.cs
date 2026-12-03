namespace Diligent;

public unsafe partial struct IQueryMethods
{
    [NativeTypeName("Bool (*)(struct IQuery *, void *, Uint32, Bool) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IQuery*, void*, uint, byte, byte> GetData;

    [NativeTypeName("void (*)(struct IQuery *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IQuery*, void> Invalidate;
}
