namespace Diligent;

public unsafe partial struct IFenceMethods
{
    [NativeTypeName("Uint64 (*)(struct IFence *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IFence*, ulong> GetCompletedValue;

    [NativeTypeName("void (*)(struct IFence *, Uint64) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IFence*, ulong, void> Signal;

    [NativeTypeName("void (*)(struct IFence *, Uint64) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IFence*, ulong, void> Wait;
}
