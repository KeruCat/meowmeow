namespace Diligent;

public unsafe partial struct IAsyncTaskMethods
{
    [NativeTypeName("ASYNC_TASK_STATUS (*)(struct IAsyncTask *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IAsyncTask*, uint, uint> Run;

    [NativeTypeName("void (*)(struct IAsyncTask *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IAsyncTask*, void> Cancel;

    [NativeTypeName("void (*)(struct IAsyncTask *, ASYNC_TASK_STATUS) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IAsyncTask*, uint, void> SetStatus;

    [NativeTypeName("ASYNC_TASK_STATUS (*)(struct IAsyncTask *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IAsyncTask*, uint> GetStatus;

    [NativeTypeName("void (*)(struct IAsyncTask *, float) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IAsyncTask*, float, void> SetPriority;

    [NativeTypeName("float (*)(struct IAsyncTask *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IAsyncTask*, float> GetPriority;

    [NativeTypeName("_Bool (*)(struct IAsyncTask *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IAsyncTask*, byte> IsFinished;

    [NativeTypeName("void (*)(struct IAsyncTask *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IAsyncTask*, void> WaitForCompletion;

    [NativeTypeName("void (*)(struct IAsyncTask *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IAsyncTask*, void> WaitUntilRunning;
}
