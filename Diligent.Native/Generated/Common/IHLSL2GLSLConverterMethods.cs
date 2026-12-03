namespace Diligent;

public unsafe partial struct IHLSL2GLSLConverterMethods
{
    [NativeTypeName("void (*)(struct IHLSL2GLSLConverter *, const Char *, IShaderSourceInputStreamFactory *, const Char *, size_t, IHLSL2GLSLConversionStream **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IHLSL2GLSLConverter*, sbyte*, IShaderSourceInputStreamFactory*, sbyte*, nuint, IHLSL2GLSLConversionStream**, void> CreateStream;
}
