namespace Diligent;

public unsafe partial struct IShaderBindingTableMethods
{
    [NativeTypeName("Bool (*)(struct IShaderBindingTable *, VERIFY_SBT_FLAGS) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderBindingTable*, uint, byte> Verify;

    [NativeTypeName("void (*)(struct IShaderBindingTable *, IPipelineState *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderBindingTable*, IPipelineState*, void> Reset;

    [NativeTypeName("void (*)(struct IShaderBindingTable *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderBindingTable*, void> ResetHitGroups;

    [NativeTypeName("void (*)(struct IShaderBindingTable *, const Char *, const void *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderBindingTable*, sbyte*, void*, uint, void> BindRayGenShader;

    [NativeTypeName("void (*)(struct IShaderBindingTable *, const Char *, Uint32, const void *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderBindingTable*, sbyte*, uint, void*, uint, void> BindMissShader;

    [NativeTypeName("void (*)(struct IShaderBindingTable *, ITopLevelAS *, const Char *, const Char *, Uint32, const Char *, const void *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderBindingTable*, ITopLevelAS*, sbyte*, sbyte*, uint, sbyte*, void*, uint, void> BindHitGroupForGeometry;

    [NativeTypeName("void (*)(struct IShaderBindingTable *, Uint32, const Char *, const void *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderBindingTable*, uint, sbyte*, void*, uint, void> BindHitGroupByIndex;

    [NativeTypeName("void (*)(struct IShaderBindingTable *, ITopLevelAS *, const Char *, Uint32, const Char *, const void *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderBindingTable*, ITopLevelAS*, sbyte*, uint, sbyte*, void*, uint, void> BindHitGroupForInstance;

    [NativeTypeName("void (*)(struct IShaderBindingTable *, ITopLevelAS *, Uint32, const Char *, const void *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderBindingTable*, ITopLevelAS*, uint, sbyte*, void*, uint, void> BindHitGroupForTLAS;

    [NativeTypeName("void (*)(struct IShaderBindingTable *, const Char *, Uint32, const void *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderBindingTable*, sbyte*, uint, void*, uint, void> BindCallableShader;
}
