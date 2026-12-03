namespace Diligent;

public unsafe partial struct ShaderUnpackInfo
{
    [NativeTypeName("struct IRenderDevice *")]
    public IRenderDevice* pDevice;

    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("void (*)(ShaderDesc *, void *)")]
    public delegate* unmanaged[Cdecl]<ShaderDesc*, void*, void> ModifyShaderDesc;

    public void* pUserData;
}
