namespace Diligent;

public unsafe partial struct BufferData
{
    [NativeTypeName("const void *")]
    public void* pData;

    [NativeTypeName("Uint64")]
    public ulong DataSize;

    [NativeTypeName("struct IDeviceContext *")]
    public IDeviceContext* pContext;
}
