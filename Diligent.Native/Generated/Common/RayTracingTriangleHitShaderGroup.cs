namespace Diligent;

public unsafe partial struct RayTracingTriangleHitShaderGroup
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    public IShader* pClosestHitShader;

    public IShader* pAnyHitShader;
}
