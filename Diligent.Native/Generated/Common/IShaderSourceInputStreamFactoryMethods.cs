namespace Diligent;

public unsafe partial struct IShaderSourceInputStreamFactoryMethods
{
    [NativeTypeName("Bool (*)(struct IShaderSourceInputStreamFactory *, const Char *, IFileStream **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderSourceInputStreamFactory*, sbyte*, IFileStream**, byte> CreateInputStream;

    [NativeTypeName("Bool (*)(struct IShaderSourceInputStreamFactory *, const Char *, CREATE_SHADER_SOURCE_INPUT_STREAM_FLAGS, IFileStream **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IShaderSourceInputStreamFactory*, sbyte*, uint, IFileStream**, byte> CreateInputStream2;
}
