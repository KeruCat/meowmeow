namespace Diligent;

public unsafe partial struct RenderPassUnpackInfo
{
    [NativeTypeName("struct IRenderDevice *")]
    public IRenderDevice* pDevice;

    [NativeTypeName("const Char *")]
    public sbyte* Name;

    [NativeTypeName("void (*)(RenderPassDesc *, void *)")]
    public delegate* unmanaged[Cdecl]<RenderPassDesc*, void*, void> ModifyRenderPassDesc;

    public void* pUserData;
}
