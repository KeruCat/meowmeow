namespace Diligent;

public unsafe partial struct IPipelineResourceSignatureMethods
{
    [NativeTypeName("void (*)(struct IPipelineResourceSignature *, IShaderResourceBinding **, Bool) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineResourceSignature*, IShaderResourceBinding**, byte, void> CreateShaderResourceBinding;

    [NativeTypeName("void (*)(struct IPipelineResourceSignature *, SHADER_TYPE, IResourceMapping *, BIND_SHADER_RESOURCES_FLAGS) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineResourceSignature*, uint, IResourceMapping*, uint, void> BindStaticResources;

    [NativeTypeName("IShaderResourceVariable *(*)(struct IPipelineResourceSignature *, SHADER_TYPE, const Char *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineResourceSignature*, uint, sbyte*, IShaderResourceVariable*> GetStaticVariableByName;

    [NativeTypeName("IShaderResourceVariable *(*)(struct IPipelineResourceSignature *, SHADER_TYPE, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineResourceSignature*, uint, uint, IShaderResourceVariable*> GetStaticVariableByIndex;

    [NativeTypeName("Uint32 (*)(struct IPipelineResourceSignature *, SHADER_TYPE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineResourceSignature*, uint, uint> GetStaticVariableCount;

    [NativeTypeName("void (*)(struct IPipelineResourceSignature *, struct IShaderResourceBinding *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineResourceSignature*, IShaderResourceBinding*, void> InitializeStaticSRBResources;

    [NativeTypeName("void (*)(struct IPipelineResourceSignature *, IPipelineResourceSignature *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineResourceSignature*, IPipelineResourceSignature*, void> CopyStaticResources;

    [NativeTypeName("Bool (*)(struct IPipelineResourceSignature *, const struct IPipelineResourceSignature *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineResourceSignature*, IPipelineResourceSignature*, byte> IsCompatibleWith;
}
