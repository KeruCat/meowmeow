namespace Diligent;

[System.Flags]
public enum _MISC_TEXTURE_FLAGS
{
    MISC_TEXTURE_FLAG_NONE = ((int)(0U)),
    MISC_TEXTURE_FLAG_GENERATE_MIPS = ((int)(1U << 0)),
    MISC_TEXTURE_FLAG_MEMORYLESS = ((int)(1U << 1)),
    MISC_TEXTURE_FLAG_SPARSE_ALIASING = ((int)(1U << 2)),
    MISC_TEXTURE_FLAG_SUBSAMPLED = ((int)(1U << 3)),
}
