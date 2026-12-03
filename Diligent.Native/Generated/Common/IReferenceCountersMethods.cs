namespace Diligent;

public unsafe partial struct IReferenceCountersMethods
{
    [NativeTypeName("ReferenceCounterValueType (*)(struct IReferenceCounters *)")]
    public delegate* unmanaged[Cdecl]<IReferenceCounters*, int> AddStrongRef;

    [NativeTypeName("ReferenceCounterValueType (*)(struct IReferenceCounters *)")]
    public delegate* unmanaged[Cdecl]<IReferenceCounters*, int> ReleaseStrongRef;

    [NativeTypeName("ReferenceCounterValueType (*)(struct IReferenceCounters *)")]
    public delegate* unmanaged[Cdecl]<IReferenceCounters*, int> AddWeakRef;

    [NativeTypeName("ReferenceCounterValueType (*)(struct IReferenceCounters *)")]
    public delegate* unmanaged[Cdecl]<IReferenceCounters*, int> ReleaseWeakRef;

    [NativeTypeName("void (*)(struct IReferenceCounters *, struct IObject **)")]
    public delegate* unmanaged[Cdecl]<IReferenceCounters*, IObject**, void> QueryObject;

    [NativeTypeName("ReferenceCounterValueType (*)(struct IReferenceCounters *)")]
    public delegate* unmanaged[Cdecl]<IReferenceCounters*, int> GetNumStrongRefs;

    [NativeTypeName("ReferenceCounterValueType (*)(struct IReferenceCounters *)")]
    public delegate* unmanaged[Cdecl]<IReferenceCounters*, int> GetNumWeakRefs;
}
