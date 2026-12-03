using System.Runtime.CompilerServices;

namespace Diligent;

public partial struct BlendStateDesc
{
    [NativeTypeName("bool")]
    public byte AlphaToCoverageEnable;

    [NativeTypeName("bool")]
    public byte IndependentBlendEnable;

    [NativeTypeName("RenderTargetBlendDesc[8]")]
    public _RenderTargets_e__FixedBuffer RenderTargets;

    [InlineArray(8)]
    public partial struct _RenderTargets_e__FixedBuffer
    {
        public RenderTargetBlendDesc e0;
    }
}
