namespace Diligent;

[System.Flags]
public enum _PSO_ARCHIVE_FLAGS
{
    PSO_ARCHIVE_FLAG_NONE = ((int)(0U)),
    PSO_ARCHIVE_FLAG_STRIP_REFLECTION = ((int)(1U << 0)),
    PSO_ARCHIVE_FLAG_DO_NOT_PACK_SIGNATURES = ((int)(1U << 1)),
}
