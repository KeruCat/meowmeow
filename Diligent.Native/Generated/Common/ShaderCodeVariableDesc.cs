namespace Diligent;

public unsafe partial struct ShaderCodeVariableDesc
{
    [NativeTypeName("const char *")]
    public sbyte* Name;

    [NativeTypeName("const char *")]
    public sbyte* TypeName;

    [NativeTypeName("SHADER_CODE_VARIABLE_CLASS")]
    public byte Class;

    [NativeTypeName("SHADER_CODE_BASIC_TYPE")]
    public byte BasicType;

    [NativeTypeName("Uint8")]
    public byte NumRows;

    [NativeTypeName("Uint8")]
    public byte NumColumns;

    [NativeTypeName("Uint32")]
    public uint Offset;

    [NativeTypeName("Uint32")]
    public uint ArraySize;

    [NativeTypeName("Uint32")]
    public uint NumMembers;

    [NativeTypeName("const struct ShaderCodeVariableDesc *")]
    public ShaderCodeVariableDesc* pMembers;
}
