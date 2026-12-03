namespace Diligent;

public unsafe partial struct IThreadPoolMethods
{
    [NativeTypeName("_Bool (*)(struct IThreadPool *, IAsyncTask *, IAsyncTask **, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IThreadPool*, IAsyncTask*, IAsyncTask**, uint, byte> EnqueueTask;

    [NativeTypeName("_Bool (*)(struct IThreadPool *, IAsyncTask *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IThreadPool*, IAsyncTask*, byte> ReprioritizeTask;

    [NativeTypeName("void (*)(struct IThreadPool *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IThreadPool*, void> ReprioritizeAllTasks;

    [NativeTypeName("_Bool (*)(struct IThreadPool *, IAsyncTask *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IThreadPool*, IAsyncTask*, byte> RemoveTask;

    [NativeTypeName("void (*)(struct IThreadPool *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IThreadPool*, void> WaitForAllTasks;

    [NativeTypeName("Uint32 (*)(struct IThreadPool *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IThreadPool*, uint> GetQueueSize;

    [NativeTypeName("Uint32 (*)(struct IThreadPool *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IThreadPool*, uint> GetRunningTaskCount;

    [NativeTypeName("void (*)(struct IThreadPool *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IThreadPool*, void> StopThreads;

    [NativeTypeName("_Bool (*)(struct IThreadPool *, Uint32, _Bool) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IThreadPool*, uint, byte, byte> ProcessTask;
}
