namespace Diligent;

public unsafe partial struct IShaderResourceBindingMethods
{
    [NativeTypeName("struct IPipelineResourceSignature *(*)(struct IShaderResourceBinding *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceBinding*, IPipelineResourceSignature*> GetPipelineResourceSignature;

    [NativeTypeName("void (*)(struct IShaderResourceBinding *, SHADER_TYPE, IResourceMapping *, BIND_SHADER_RESOURCES_FLAGS) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceBinding*, uint, IResourceMapping*, uint, void> BindResources;

    [NativeTypeName("SHADER_RESOURCE_VARIABLE_TYPE_FLAGS (*)(struct IShaderResourceBinding *, SHADER_TYPE, IResourceMapping *, BIND_SHADER_RESOURCES_FLAGS) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceBinding*, uint, IResourceMapping*, uint, uint> CheckResources;

    [NativeTypeName("IShaderResourceVariable *(*)(struct IShaderResourceBinding *, SHADER_TYPE, const Char *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceBinding*, uint, sbyte*, IShaderResourceVariable*> GetVariableByName;

    [NativeTypeName("Uint32 (*)(struct IShaderResourceBinding *, SHADER_TYPE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceBinding*, uint, uint> GetVariableCount;

    [NativeTypeName("IShaderResourceVariable *(*)(struct IShaderResourceBinding *, SHADER_TYPE, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceBinding*, uint, uint, IShaderResourceVariable*> GetVariableByIndex;

    [NativeTypeName("Bool (*)(struct IShaderResourceBinding *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceBinding*, byte> StaticResourcesInitialized;
}
