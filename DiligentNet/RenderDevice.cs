using Diligent;
using DiligentNet.Native;

namespace DiligentNet;

/// <summary>Creates GPU resources.</summary>
public sealed unsafe class RenderDevice : DiligentObject
{
    internal RenderDevice(nint handle, bool owned) : base(handle, owned) { }

    public Texture CreateTexture(TextureDescription description)
    {
        ArgumentNullException.ThrowIfNull(description);

        using var name = new Utf8String(description.Name);

        var desc = Defaults.Of<TextureDesc>();
        desc._DeviceObjectAttribs.Name = name.Pointer;
        desc.Type = (byte)description.Dimension;
        desc.Width = description.Width;
        desc.Height = description.Height;
        desc.ArraySize = description.ArraySizeOrDepth;
        desc.Format = (ushort)description.Format;
        desc.MipLevels = description.MipLevels;
        desc.BindFlags = (uint)description.BindFlags;
        desc.Usage = (byte)description.Usage;
        desc.CPUAccessFlags = (byte)description.CpuAccess;

        var device = (IRenderDevice*)Handle;
        ITexture* texture = null;
        device->pVtbl->RenderDevice.CreateTexture(device, &desc, null, &texture);

        if (texture == null)
            throw DiligentException.Failed($"Could not create the texture '{description.Name}'.");

        return new Texture((nint)texture, description.Width, description.Height);
    }
}
