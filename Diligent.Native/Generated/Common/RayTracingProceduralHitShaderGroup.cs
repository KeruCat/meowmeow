namespace Diligent;

public unsafe partial struct RayTracingProceduralHitShaderGroup
{
    [NativeTypeName("const Char *")]
    public sbyte* Name;

    public IShader* pIntersectionShader;

    public IShader* pClosestHitShader;

    public IShader* pAnyHitShader;
}
