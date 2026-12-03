namespace Diligent;

public unsafe partial struct ShaderCodeBufferDesc
{
    [NativeTypeName("Uint32")]
    public uint Size;

    [NativeTypeName("Uint32")]
    public uint NumVariables;

    [NativeTypeName("const ShaderCodeVariableDesc *")]
    public ShaderCodeVariableDesc* pVariables;
}
