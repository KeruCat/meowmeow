namespace Diligent;

public unsafe partial struct ShaderMacro
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("const Char *")]
    public sbyte* Definition;
}
