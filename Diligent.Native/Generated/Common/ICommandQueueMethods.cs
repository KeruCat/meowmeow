namespace Diligent;

public unsafe partial struct ICommandQueueMethods
{
    [NativeTypeName("Uint64 (*)(struct ICommandQueue *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ICommandQueue*, ulong> GetNextFenceValue;

    [NativeTypeName("Uint64 (*)(struct ICommandQueue *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ICommandQueue*, ulong> GetCompletedFenceValue;

    [NativeTypeName("Uint64 (*)(struct ICommandQueue *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<ICommandQueue*, ulong> WaitForIdle;
}
