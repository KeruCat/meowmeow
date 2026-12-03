namespace Diligent;

public unsafe partial struct ImmediateContextCreateInfo
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("Uint8")]
    public byte QueueId;

    [NativeTypeName("QUEUE_PRIORITY")]
    public byte Priority;
}
