namespace Diligent;

public unsafe partial struct OpenXRAttribs
{
    public void* GetInstanceProcAddr;

    [NativeTypeName("Uint64")]
    public ulong Instance;

    [NativeTypeName("Uint64")]
    public ulong SystemId;
}
