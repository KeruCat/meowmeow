namespace Diligent;

public unsafe partial struct RayTracingGeneralShaderGroup
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    public IShader* pShader;
}
