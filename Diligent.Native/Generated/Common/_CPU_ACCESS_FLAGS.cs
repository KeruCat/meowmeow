namespace Diligent;

[System.Flags]
public enum _CPU_ACCESS_FLAGS
{
    CPU_ACCESS_NONE = ((int)(0U)),
    CPU_ACCESS_READ = ((int)(1U << 0)),
    CPU_ACCESS_WRITE = ((int)(1U << 1)),
    CPU_ACCESS_FLAG_LAST = CPU_ACCESS_WRITE,
}
