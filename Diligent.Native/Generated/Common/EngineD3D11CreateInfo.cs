namespace Diligent;

public partial struct EngineD3D11CreateInfo
{
    [NativeTypeName("struct EngineCreateInfo")]
    public EngineCreateInfo _EngineCreateInfo;

    [NativeTypeName("D3D11_VALIDATION_FLAGS")]
    public uint D3D11ValidationFlags;
}
