namespace Diligent;

public unsafe partial struct ShaderMacroArray
{
    [NativeTypeName("const ShaderMacro *")]
    public ShaderMacro* Elements;

    [NativeTypeName("Uint32")]
    public uint Count;
}
