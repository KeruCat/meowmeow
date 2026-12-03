using System.Runtime.CompilerServices;

namespace Diligent;

public unsafe partial struct DeviceContextDesc
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("COMMAND_QUEUE_TYPE")]
    public byte QueueType;

    [NativeTypeName("bool")]
    public byte IsDeferred;

    [NativeTypeName("Uint8")]
    public byte ContextId;

    [NativeTypeName("Uint8")]
    public byte QueueId;

    [NativeTypeName("Uint32[3]")]
    public _TextureCopyGranularity_e__FixedBuffer TextureCopyGranularity;

    [InlineArray(3)]
    public partial struct _TextureCopyGranularity_e__FixedBuffer
    {
        public uint e0;
    }
}
