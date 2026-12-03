namespace Diligent;

[System.Flags]
public enum _PSO_CACHE_MODE
{
    PSO_CACHE_MODE_LOAD = ((int)(1U << 0)),
    PSO_CACHE_MODE_STORE = ((int)(1U << 1)),
    PSO_CACHE_MODE_LOAD_STORE = PSO_CACHE_MODE_LOAD | PSO_CACHE_MODE_STORE,
}
