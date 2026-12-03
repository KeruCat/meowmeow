using System.Runtime.InteropServices;

namespace Diligent;

public static unsafe partial class Methods
{
    [NativeTypeName("const Bool")]
    public const bool False = (0) != 0;

    [NativeTypeName("const Bool")]
    public const bool True = (1) != 0;

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_Unknown = new INTERFACE_ID
    {
        Data1 = 0,
        Data2 = 0,
        Data3 = 0,
        Data4 = new byte[8]
        {
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
        },
    };

    [NativeTypeName("const struct INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_DataBlob = new INTERFACE_ID
    {
        Data1 = 0xf578ff0d,
        Data2 = 0xabd2,
        Data3 = 0x4514,
        Data4 = new byte[8]
        {
            0x9d,
            0x32,
            0x7c,
            0xb4,
            0x54,
            0xd4,
            0xa7,
            0x3b,
        },
    };

    [NativeTypeName("const struct INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_FileStream = new INTERFACE_ID
    {
        Data1 = 0xe67f386c,
        Data2 = 0x6a5a,
        Data3 = 0x4a24,
        Data4 = new byte[8]
        {
            0xa0,
            0xce,
            0xc6,
            0x64,
            0x35,
            0x46,
            0x5d,
            0x41,
        },
    };

    [NativeTypeName("const Uint32")]
    public const uint MAX_BUFFER_SLOTS = 32;

    [NativeTypeName("const Uint32")]
    public const uint MAX_RENDER_TARGETS = 8;

    [NativeTypeName("const Uint32")]
    public const uint MAX_VIEWPORTS = 16;

    [NativeTypeName("const Uint32")]
    public const uint MAX_RESOURCE_SIGNATURES = 8;

    [NativeTypeName("const Uint32")]
    public const uint MAX_ADAPTER_QUEUES = 16;

    [NativeTypeName("const Uint32")]
    public const uint DEFAULT_ADAPTER_ID = 0xFFFFFFFFU;

    [NativeTypeName("const Uint8")]
    public const byte DEFAULT_QUEUE_ID = 0xFF;

    [NativeTypeName("const Uint32")]
    public const uint MAX_SHADING_RATES = 9;

    [NativeTypeName("const Uint32")]
    public const uint SHADING_RATE_X_SHIFT = 2;

    [NativeTypeName("const Uint32")]
    public const uint MAX_INLINE_CONSTANTS = 64;

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_AsyncTask = new INTERFACE_ID
    {
        Data1 = 0xb06d1dda,
        Data2 = 0xaea0,
        Data3 = 0x4cfd,
        Data4 = new byte[8]
        {
            0x96,
            0x9a,
            0xc8,
            0xe2,
            0x1,
            0x1d,
            0xc2,
            0x94,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_ThreadPool = new INTERFACE_ID
    {
        Data1 = 0x8bb92b5e,
        Data2 = 0x3eab,
        Data3 = 0x4cc3,
        Data4 = new byte[8]
        {
            0x9d,
            0xa2,
            0x54,
            0x70,
            0xdb,
            0xba,
            0x71,
            0x20,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_DeviceObject = new INTERFACE_ID
    {
        Data1 = 0x5b4cca0b,
        Data2 = 0x5075,
        Data3 = 0x4230,
        Data4 = new byte[8]
        {
            0x97,
            0x59,
            0xf4,
            0x87,
            0x69,
            0xee,
            0x55,
            0x2,
        },
    };

    [NativeTypeName("const struct INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_BufferView = new INTERFACE_ID
    {
        Data1 = 0xe2e83490,
        Data2 = 0xe9d2,
        Data3 = 0x495b,
        Data4 = new byte[8]
        {
            0x9a,
            0x83,
            0xab,
            0xb4,
            0x13,
            0xa3,
            0x8b,
            0x7,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_Buffer = new INTERFACE_ID
    {
        Data1 = 0xec47ead3,
        Data2 = 0xa2c4,
        Data3 = 0x44f2,
        Data4 = new byte[8]
        {
            0x81,
            0xc5,
            0x52,
            0x48,
            0xd1,
            0x4f,
            0x10,
            0xe4,
        },
    };

    [NativeTypeName("const struct INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_CommandList = new INTERFACE_ID
    {
        Data1 = 0xc38c68f2,
        Data2 = 0x8a8c,
        Data3 = 0x4ed5,
        Data4 = new byte[8]
        {
            0xb7,
            0xee,
            0x69,
            0x12,
            0x6e,
            0x75,
            0xdc,
            0xd8,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_CommandQueue = new INTERFACE_ID
    {
        Data1 = 0xff427f7,
        Data2 = 0x6284,
        Data3 = 0x409e,
        Data4 = new byte[8]
        {
            0x81,
            0x61,
            0xa0,
            0x23,
            0xca,
            0x7,
            0xef,
            0x5d,
        },
    };

    [NativeTypeName("const Uint32")]
    public const uint MAX_LAYOUT_ELEMENTS = 16;

    [NativeTypeName("const Uint32")]
    public const uint LAYOUT_ELEMENT_AUTO_OFFSET = 0xFFFFFFFFU;

    [NativeTypeName("const Uint32")]
    public const uint LAYOUT_ELEMENT_AUTO_STRIDE = 0xFFFFFFFFU;

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_Shader = new INTERFACE_ID
    {
        Data1 = 0x2989b45c,
        Data2 = 0x143d,
        Data3 = 0x4886,
        Data4 = new byte[8]
        {
            0xb8,
            0x9c,
            0xc3,
            0x27,
            0x1c,
            0x2d,
            0xcc,
            0x5d,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_IShaderSourceInputStreamFactory = new INTERFACE_ID
    {
        Data1 = 0x3ea98781,
        Data2 = 0x82f,
        Data3 = 0x4413,
        Data4 = new byte[8]
        {
            0x8c,
            0x30,
            0xb9,
            0xba,
            0x6d,
            0x82,
            0xdb,
            0xb7,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_TextureView = new INTERFACE_ID
    {
        Data1 = 0x5b2ea04e,
        Data2 = 0x8128,
        Data3 = 0x45e4,
        Data4 = new byte[8]
        {
            0xaa,
            0x4d,
            0x6d,
            0xc7,
            0xe7,
            0xd,
            0xc4,
            0x24,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_Texture = new INTERFACE_ID
    {
        Data1 = 0xa64b0e60,
        Data2 = 0x1b5e,
        Data3 = 0x4cfd,
        Data4 = new byte[8]
        {
            0xb8,
            0x80,
            0x66,
            0x3a,
            0x1a,
            0xdc,
            0xbe,
            0x98,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_Sampler = new INTERFACE_ID
    {
        Data1 = 0x595a59bf,
        Data2 = 0xfa81,
        Data3 = 0x4855,
        Data4 = new byte[8]
        {
            0xbc,
            0x5e,
            0xc0,
            0xe0,
            0x48,
            0x74,
            0x5a,
            0x95,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_ResourceMapping = new INTERFACE_ID
    {
        Data1 = 0x6c1ac7a6,
        Data2 = 0xb429,
        Data3 = 0x4139,
        Data4 = new byte[8]
        {
            0x94,
            0x33,
            0x9e,
            0x54,
            0xe9,
            0x3e,
            0x38,
            0x4a,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_ShaderResourceVariable = new INTERFACE_ID
    {
        Data1 = 0xd57df3f,
        Data2 = 0x977d,
        Data3 = 0x4c8f,
        Data4 = new byte[8]
        {
            0xb6,
            0x4c,
            0x66,
            0x75,
            0x81,
            0x4b,
            0xc8,
            0xc,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_ShaderResourceBinding = new INTERFACE_ID
    {
        Data1 = 0x61f8774,
        Data2 = 0x9a09,
        Data3 = 0x48e8,
        Data4 = new byte[8]
        {
            0x84,
            0x11,
            0xb5,
            0xbd,
            0x20,
            0x56,
            0x1,
            0x4,
        },
    };

    [NativeTypeName("const struct INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_RenderPass = new INTERFACE_ID
    {
        Data1 = 0xb818dec7,
        Data2 = 0x174d,
        Data3 = 0x447a,
        Data4 = new byte[8]
        {
            0xa8,
            0xe4,
            0x94,
            0xd2,
            0x1c,
            0x57,
            0xb4,
            0xa,
        },
    };

    [NativeTypeName("const Uint32")]
    public const uint ATTACHMENT_UNUSED = 0xFFFFFFFFU;

    [NativeTypeName("const Uint32")]
    public const uint SUBPASS_EXTERNAL = 0xFFFFFFFFU;

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_PipelineResourceSignature = new INTERFACE_ID
    {
        Data1 = 0xdce499a5,
        Data2 = 0xf812,
        Data3 = 0x4c93,
        Data4 = new byte[8]
        {
            0xb1,
            0x8,
            0xd6,
            0x84,
            0xa0,
            0xb5,
            0x61,
            0x18,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_PipelineStateCache = new INTERFACE_ID
    {
        Data1 = 0x6ac86f22,
        Data2 = 0xfff4,
        Data3 = 0x493c,
        Data4 = new byte[8]
        {
            0x8c,
            0x1f,
            0xc5,
            0x39,
            0xd9,
            0x34,
            0xf4,
            0xbc,
        },
    };

    [NativeTypeName("const struct INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_PipelineState = new INTERFACE_ID
    {
        Data1 = 0x6084ae5,
        Data2 = 0x6a71,
        Data3 = 0x4fe8,
        Data4 = new byte[8]
        {
            0x84,
            0xb9,
            0x39,
            0x5d,
            0xd4,
            0x89,
            0xa2,
            0x8c,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_Fence = new INTERFACE_ID
    {
        Data1 = 0x3b19184d,
        Data2 = 0x32ab,
        Data3 = 0x4701,
        Data4 = new byte[8]
        {
            0x84,
            0xf4,
            0x9a,
            0xc,
            0x3,
            0xae,
            0x16,
            0x72,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_Query = new INTERFACE_ID
    {
        Data1 = 0x70f2a88a,
        Data2 = 0xf8be,
        Data3 = 0x4901,
        Data4 = new byte[8]
        {
            0x8f,
            0x5,
            0x2f,
            0x72,
            0xfa,
            0x69,
            0x5b,
            0xa0,
        },
    };

    [NativeTypeName("const struct INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_Framebuffer = new INTERFACE_ID
    {
        Data1 = 0x5da9e47,
        Data2 = 0x3ca6,
        Data3 = 0x4f96,
        Data4 = new byte[8]
        {
            0xa9,
            0x67,
            0x1d,
            0xdd,
            0xc5,
            0x31,
            0x81,
            0xa6,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_SwapChain = new INTERFACE_ID
    {
        Data1 = 0x1c703b77,
        Data2 = 0x6607,
        Data3 = 0x4eec,
        Data4 = new byte[8]
        {
            0xb1,
            0xfe,
            0x15,
            0xc8,
            0x2d,
            0x3b,
            0x41,
            0x30,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_BottomLevelAS = new INTERFACE_ID
    {
        Data1 = 0xe56f5755,
        Data2 = 0xfe5e,
        Data3 = 0x496c,
        Data4 = new byte[8]
        {
            0xbf,
            0xa7,
            0xbc,
            0xd5,
            0x35,
            0x36,
            0xf,
            0xf7,
        },
    };

    [NativeTypeName("const Uint32")]
    public const uint INVALID_INDEX = 0xFFFFFFFFU;

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_TopLevelAS = new INTERFACE_ID
    {
        Data1 = 0x16561861,
        Data2 = 0x294b,
        Data3 = 0x4804,
        Data4 = new byte[8]
        {
            0x96,
            0xfa,
            0x17,
            0x17,
            0x33,
            0x3f,
            0x76,
            0x9a,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_ShaderBindingTable = new INTERFACE_ID
    {
        Data1 = 0x1ee12101,
        Data2 = 0x7010,
        Data3 = 0x4825,
        Data4 = new byte[8]
        {
            0xaa,
            0x8e,
            0xac,
            0x6b,
            0xb9,
            0x85,
            0x8b,
            0xd6,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_DeviceMemory = new INTERFACE_ID
    {
        Data1 = 0x815f7ae1,
        Data2 = 0x84a8,
        Data3 = 0x4add,
        Data4 = new byte[8]
        {
            0xa9,
            0x3b,
            0x3e,
            0x28,
            0xc1,
            0x71,
            0x1d,
            0x5e,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_DeviceContext = new INTERFACE_ID
    {
        Data1 = 0xdc92711b,
        Data2 = 0xa1be,
        Data3 = 0x4319,
        Data4 = new byte[8]
        {
            0xb2,
            0xbd,
            0xc6,
            0x62,
            0xd1,
            0xcc,
            0x19,
            0xe4,
        },
    };

    [NativeTypeName("const Uint32")]
    public const uint TLAS_INSTANCE_OFFSET_AUTO = 0xFFFFFFFFU;

    [NativeTypeName("const Uint32")]
    public const uint TLAS_INSTANCE_DATA_SIZE = 64;

    [NativeTypeName("const Uint32")]
    public const uint REMAINING_MIP_LEVELS = 0xFFFFFFFFU;

    [NativeTypeName("const Uint32")]
    public const uint REMAINING_ARRAY_SLICES = 0xFFFFFFFFU;


    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_EngineFactory = new INTERFACE_ID
    {
        Data1 = 0xd932b052,
        Data2 = 0x4ed6,
        Data3 = 0x4729,
        Data4 = new byte[8]
        {
            0xa5,
            0x32,
            0xf3,
            0x1d,
            0xee,
            0xc1,
            0x0,
            0xf3,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_RenderDevice = new INTERFACE_ID
    {
        Data1 = 0xf0e9b607,
        Data2 = 0xae33,
        Data3 = 0x4b2b,
        Data4 = new byte[8]
        {
            0xb1,
            0xaf,
            0xa8,
            0xb2,
            0xc3,
            0x10,
            0x40,
            0x22,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_Dearchiver = new INTERFACE_ID
    {
        Data1 = 0xacb3f67a,
        Data2 = 0xce3b,
        Data3 = 0x4212,
        Data4 = new byte[8]
        {
            0x95,
            0x92,
            0x87,
            0x91,
            0x22,
            0xd3,
            0xc1,
            0x91,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_EngineFactoryVk = new INTERFACE_ID
    {
        Data1 = 0xf554eee4,
        Data2 = 0x57c2,
        Data3 = 0x4637,
        Data4 = new byte[8]
        {
            0xa5,
            0x8,
            0x85,
            0xbe,
            0x80,
            0xdc,
            0x65,
            0x7c,
        },
    };


    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_HLSL2GLSLConversionStream = new INTERFACE_ID
    {
        Data1 = 0x1fde020a,
        Data2 = 0x9c73,
        Data3 = 0x4a76,
        Data4 = new byte[8]
        {
            0x8a,
            0xef,
            0xc2,
            0xc6,
            0xc2,
            0xcf,
            0xe,
            0xa5,
        },
    };

    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_HLSL2GLSLConverter = new INTERFACE_ID
    {
        Data1 = 0x44a21160,
        Data2 = 0x77e0,
        Data3 = 0x4ddc,
        Data4 = new byte[8]
        {
            0xa5,
            0x7e,
            0xb8,
            0xb8,
            0xb6,
            0x5b,
            0x53,
            0x42,
        },
    };


    [NativeTypeName("const INTERFACE_ID")]
    public static readonly INTERFACE_ID IID_EngineFactoryOpenGL = new INTERFACE_ID
    {
        Data1 = 0x9baac767,
        Data2 = 0x2cc,
        Data3 = 0x4ffa,
        Data4 = new byte[8]
        {
            0x9e,
            0x4b,
            0xe1,
            0x34,
            0xf,
            0x57,
            0x2c,
            0x49,
        },
    };

}
