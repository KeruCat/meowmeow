namespace Diligent;

public unsafe partial struct IBufferViewMethods
{
    [NativeTypeName("struct IBuffer *(*)(struct IBufferView *) __attribute__((cdecl))")]
    public delegate* unmanaged[Cdecl]<IBufferView*, IBuffer*> GetBuffer;
}
