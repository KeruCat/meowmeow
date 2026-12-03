namespace Diligent;

public unsafe partial struct IShaderMethods
{
    [NativeTypeName("Uint32 (*)(struct IShader *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShader*, uint> GetResourceCount;

    [NativeTypeName("void (*)(struct IShader *, Uint32, ShaderResourceDesc *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShader*, uint, ShaderResourceDesc*, void> GetResourceDesc;

    [NativeTypeName("const ShaderCodeBufferDesc *(*)(struct IShader *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShader*, uint, ShaderCodeBufferDesc*> GetConstantBufferDesc;

    [NativeTypeName("void (*)(struct IShader *, const void **, Uint64 *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShader*, void**, ulong*, void> GetBytecode;

    [NativeTypeName("SHADER_STATUS (*)(struct IShader *, _Bool) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShader*, byte, uint> GetStatus;
}
