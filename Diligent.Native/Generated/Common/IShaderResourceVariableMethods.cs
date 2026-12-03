namespace Diligent;

public unsafe partial struct IShaderResourceVariableMethods
{
    [NativeTypeName("void (*)(struct IShaderResourceVariable *, IDeviceObject *, SET_SHADER_RESOURCE_FLAGS) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceVariable*, IDeviceObject*, uint, void> Set;

    [NativeTypeName("void (*)(struct IShaderResourceVariable *, IDeviceObject *const *, Uint32, Uint32, SET_SHADER_RESOURCE_FLAGS) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceVariable*, IDeviceObject**, uint, uint, uint, void> SetArray;

    [NativeTypeName("void (*)(struct IShaderResourceVariable *, IDeviceObject *, Uint64, Uint64, Uint32, SET_SHADER_RESOURCE_FLAGS) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceVariable*, IDeviceObject*, ulong, ulong, uint, uint, void> SetBufferRange;

    [NativeTypeName("void (*)(struct IShaderResourceVariable *, Uint32, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceVariable*, uint, uint, void> SetBufferOffset;

    [NativeTypeName("void (*)(struct IShaderResourceVariable *, const void *, Uint32, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceVariable*, void*, uint, uint, void> SetInlineConstants;

    [NativeTypeName("SHADER_RESOURCE_VARIABLE_TYPE (*)(struct IShaderResourceVariable *) __attribute__((cdecl))")]
    public new delegate* unmanaged[Cdecl]<IShaderResourceVariable*, byte> GetType;

    [NativeTypeName("void (*)(struct IShaderResourceVariable *, ShaderResourceDesc *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceVariable*, ShaderResourceDesc*, void> GetResourceDesc;

    [NativeTypeName("Uint32 (*)(struct IShaderResourceVariable *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceVariable*, uint> GetIndex;

    [NativeTypeName("IDeviceObject *(*)(struct IShaderResourceVariable *, Uint32) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderResourceVariable*, uint, IDeviceObject*> Get;
}
