using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct ShadingRateAttachment
{
    public AttachmentReference Attachment;

    [NativeTypeName("Uint32[2]")]
    public _TileSize_e__FixedBuffer TileSize;

    [InlineArray(2)]
    public partial struct _TileSize_e__FixedBuffer
    {
        public uint e0;
    }
}
