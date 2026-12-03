using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct CommandQueueInfo
{
    [NativeTypeName("COMMAND_QUEUE_TYPE")]
    public byte QueueType;

    [NativeTypeName("Uint32")]
    public uint MaxDeviceContexts;

    [NativeTypeName("Uint32[3]")]
    public _TextureCopyGranularity_e__FixedBuffer TextureCopyGranularity;

    [InlineArray(3)]
    public partial struct _TextureCopyGranularity_e__FixedBuffer
    {
        public uint e0;
    }
}
