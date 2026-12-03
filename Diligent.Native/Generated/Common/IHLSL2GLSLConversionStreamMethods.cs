namespace Diligent;

public unsafe partial struct IHLSL2GLSLConversionStreamMethods
{
    [NativeTypeName("void (*)(struct IHLSL2GLSLConversionStream *, const Char *, SHADER_TYPE, _Bool, const char *, _Bool, _Bool, IDataBlob **) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IHLSL2GLSLConversionStream*, sbyte*, uint, byte, sbyte*, byte, byte, IDataBlob**, void> Convert;
}
