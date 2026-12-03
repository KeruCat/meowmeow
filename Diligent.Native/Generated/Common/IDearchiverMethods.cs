namespace Diligent;

public unsafe partial struct IDearchiverMethods
{
    [NativeTypeName("Bool (*)(struct IDearchiver *, const IDataBlob *, Uint32, Bool) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDearchiver*, IDataBlob*, uint, byte, byte> LoadArchive;

    [NativeTypeName("void (*)(struct IDearchiver *, const ShaderUnpackInfo *, IShader **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDearchiver*, ShaderUnpackInfo*, IShader**, void> UnpackShader;

    [NativeTypeName("void (*)(struct IDearchiver *, const PipelineStateUnpackInfo *, IPipelineState **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDearchiver*, PipelineStateUnpackInfo*, IPipelineState**, void> UnpackPipelineState;

    [NativeTypeName("void (*)(struct IDearchiver *, const ResourceSignatureUnpackInfo *, IPipelineResourceSignature **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDearchiver*, ResourceSignatureUnpackInfo*, IPipelineResourceSignature**, void> UnpackResourceSignature;

    [NativeTypeName("void (*)(struct IDearchiver *, const RenderPassUnpackInfo *, IRenderPass **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDearchiver*, RenderPassUnpackInfo*, IRenderPass**, void> UnpackRenderPass;

    [NativeTypeName("Bool (*)(struct IDearchiver *, IDataBlob **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDearchiver*, IDataBlob**, byte> Store;

    [NativeTypeName("void (*)(struct IDearchiver *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDearchiver*, void> Reset;

    [NativeTypeName("Uint32 (*)(struct IDearchiver *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IDearchiver*, uint> GetContentVersion;
}
