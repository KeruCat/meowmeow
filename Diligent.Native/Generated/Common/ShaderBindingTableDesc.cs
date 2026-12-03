namespace Diligent;

public unsafe partial struct ShaderBindingTableDesc
{
    [NativeTypeName("struct DeviceObjectAttribs")]
    public DeviceObjectAttribs _DeviceObjectAttribs;

    public IPipelineState* pPSO;
}
