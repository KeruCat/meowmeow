namespace Diligent;

[System.Flags]
public enum _BIND_FLAGS
{
    BIND_NONE = 0,
    BIND_VERTEX_BUFFER = ((int)(1U << 0)),
    BIND_INDEX_BUFFER = ((int)(1U << 1)),
    BIND_UNIFORM_BUFFER = ((int)(1U << 2)),
    BIND_SHADER_RESOURCE = ((int)(1U << 3)),
    BIND_STREAM_OUTPUT = ((int)(1U << 4)),
    BIND_RENDER_TARGET = ((int)(1U << 5)),
    BIND_DEPTH_STENCIL = ((int)(1U << 6)),
    BIND_UNORDERED_ACCESS = ((int)(1U << 7)),
    BIND_INDIRECT_DRAW_ARGS = ((int)(1U << 8)),
    BIND_INPUT_ATTACHMENT = ((int)(1U << 9)),
    BIND_RAY_TRACING = ((int)(1U << 10)),
    BIND_SHADING_RATE = ((int)(1U << 11)),
    BIND_FLAG_LAST = BIND_SHADING_RATE,
}
