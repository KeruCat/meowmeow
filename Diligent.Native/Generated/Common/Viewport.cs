namespace Diligent;

public partial struct Viewport
{
    [NativeTypeName("Float32")]
    public float TopLeftX;

    [NativeTypeName("Float32")]
    public float TopLeftY;

    [NativeTypeName("Float32")]
    public float Width;

    [NativeTypeName("Float32")]
    public float Height;

    [NativeTypeName("Float32")]
    public float MinDepth;

    [NativeTypeName("Float32")]
    public float MaxDepth;
}
