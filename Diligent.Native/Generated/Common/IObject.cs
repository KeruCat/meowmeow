namespace Diligent;

public unsafe partial struct IObject
{
    [NativeTypeName("struct IObjectVtbl *")]
    public IObjectVtbl* pVtbl;
}
