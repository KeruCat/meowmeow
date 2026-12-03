using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Diligent;

public unsafe partial struct ShaderCreateInfo
{
    [NativeTypeName("const Char *")]
    public sbyte* FilePath;

    public IShaderSourceInputStreamFactory* pShaderSourceStreamFactory;

    [NativeTypeName("const Char *")]
    public sbyte* Source;

    [NativeTypeName("const void *")]
    public void* ByteCode;

    [NativeTypeName("__AnonymousRecord_Shader_L503_C5")]
    public _Anonymous_e__Union Anonymous;

    [NativeTypeName("const Char *")]
    public sbyte* EntryPoint;

    public ShaderMacroArray Macros;

    public ShaderDesc Desc;

    [NativeTypeName("SHADER_SOURCE_LANGUAGE")]
    public uint SourceLanguage;

    [NativeTypeName("SHADER_COMPILER")]
    public uint ShaderCompiler;

    [NativeTypeName("ShaderVersion")]
    public Version HLSLVersion;

    [NativeTypeName("ShaderVersion")]
    public Version GLSLVersion;

    [NativeTypeName("ShaderVersion")]
    public Version GLESSLVersion;

    [NativeTypeName("ShaderVersion")]
    public Version MSLVersion;

    [NativeTypeName("SHADER_COMPILE_FLAGS")]
    public uint CompileFlags;

    [NativeTypeName("SHADER_OPTIMIZATION_LEVEL")]
    public byte ShaderOptimizationLevel;

    [NativeTypeName("_Bool")]
    public byte LoadConstantBufferReflection;

    [NativeTypeName("const char *")]
    public sbyte* GLSLExtensions;

    [NativeTypeName("const char *")]
    public sbyte* WebGPUEmulatedArrayIndexSuffix;

    [UnscopedRef]
    public ref nuint SourceLength
    {
        get
        {
            return ref Anonymous.SourceLength;
        }
    }

    [UnscopedRef]
    public ref nuint ByteCodeSize
    {
        get
        {
            return ref Anonymous.ByteCodeSize;
        }
    }

    [StructLayout(LayoutKind.Explicit)]
    public partial struct _Anonymous_e__Union
    {
        [FieldOffset(0)]
        [NativeTypeName("size_t")]
        public nuint SourceLength;

        [FieldOffset(0)]
        [NativeTypeName("size_t")]
        public nuint ByteCodeSize;
    }
}
