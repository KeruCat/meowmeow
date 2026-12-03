namespace Diligent;

public unsafe partial struct IPipelineStateMethods
{
    [NativeTypeName("const GraphicsPipelineDesc *(*)(struct IPipelineState *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, GraphicsPipelineDesc*> GetGraphicsPipelineDesc;

    [NativeTypeName("const RayTracingPipelineDesc *(*)(struct IPipelineState *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, RayTracingPipelineDesc*> GetRayTracingPipelineDesc;

    [NativeTypeName("const TilePipelineDesc *(*)(struct IPipelineState *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, TilePipelineDesc*> GetTilePipelineDesc;

    [NativeTypeName("void (*)(struct IPipelineState *, SHADER_TYPE, IResourceMapping *, BIND_SHADER_RESOURCES_FLAGS) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, uint, IResourceMapping*, uint, void> BindStaticResources;

    [NativeTypeName("Uint32 (*)(struct IPipelineState *, SHADER_TYPE) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, uint, uint> GetStaticVariableCount;

    [NativeTypeName("IShaderResourceVariable *(*)(struct IPipelineState *, SHADER_TYPE, const Char *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, uint, sbyte*, IShaderResourceVariable*> GetStaticVariableByName;

    [NativeTypeName("IShaderResourceVariable *(*)(struct IPipelineState *, SHADER_TYPE, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, uint, uint, IShaderResourceVariable*> GetStaticVariableByIndex;

    [NativeTypeName("void (*)(struct IPipelineState *, IShaderResourceBinding **, Bool) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, IShaderResourceBinding**, byte, void> CreateShaderResourceBinding;

    [NativeTypeName("void (*)(struct IPipelineState *, struct IShaderResourceBinding *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, IShaderResourceBinding*, void> InitializeStaticSRBResources;

    [NativeTypeName("void (*)(struct IPipelineState *, IPipelineState *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, IPipelineState*, void> CopyStaticResources;

    [NativeTypeName("_Bool (*)(struct IPipelineState *, const struct IPipelineState *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, IPipelineState*, byte> IsCompatibleWith;

    [NativeTypeName("Uint32 (*)(struct IPipelineState *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, uint> GetResourceSignatureCount;

    [NativeTypeName("IPipelineResourceSignature *(*)(struct IPipelineState *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, uint, IPipelineResourceSignature*> GetResourceSignature;

    [NativeTypeName("PIPELINE_STATE_STATUS (*)(struct IPipelineState *, _Bool) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IPipelineState*, byte, uint> GetStatus;
}
