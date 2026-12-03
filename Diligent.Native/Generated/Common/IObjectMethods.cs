namespace Diligent;

public unsafe partial struct IObjectMethods
{
    [NativeTypeName("void (*)(struct IObject *, const struct INTERFACE_ID *, struct IObject **)")]
    public delegate* unmanaged[Cdecl]<IObject*, INTERFACE_ID*, IObject**, void> QueryInterface;

    [NativeTypeName("ReferenceCounterValueType (*)(struct IObject *)")]
    public delegate* unmanaged[Cdecl]<IObject*, int> AddRef;

    [NativeTypeName("ReferenceCounterValueType (*)(struct IObject *)")]
    public delegate* unmanaged[Cdecl]<IObject*, int> Release;

    [NativeTypeName("struct IReferenceCounters *(*)(struct IObject *)")]
    public delegate* unmanaged[Cdecl]<IObject*, IReferenceCounters*> GetReferenceCounters;
}
