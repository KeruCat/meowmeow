using Diligent;

namespace DiligentNet;

/// <summary>Checks the whole stack on the machine it runs on, without a window.</summary>
public static class SelfTest
{
    /// <summary>
    /// Creates a Vulkan device, clears a small render target to a known colour, copies it to a staging
    /// texture and reads one pixel back. Returns a one-line report that starts with OK or FAILED.
    /// </summary>
    public static string RunHeadlessClear()
    {
        try
        {
            using var gpu = GraphicsDevice.Create();

            using var target = gpu.Device.CreateTexture(new TextureDescription
            {
                Name = "selftest target",
                Width = 16,
                Height = 16,
                Format = _TEXTURE_FORMAT.TEX_FORMAT_RGBA8_UNORM,
                BindFlags = _BIND_FLAGS.BIND_RENDER_TARGET,
            });

            using var staging = gpu.Device.CreateTexture(new TextureDescription
            {
                Name = "selftest staging",
                Width = 16,
                Height = 16,
                Format = _TEXTURE_FORMAT.TEX_FORMAT_RGBA8_UNORM,
                Usage = _USAGE.USAGE_STAGING,
                CpuAccess = _CPU_ACCESS_FLAGS.CPU_ACCESS_READ,
            });

            var view = target.GetDefaultView(_TEXTURE_VIEW_TYPE.TEXTURE_VIEW_RENDER_TARGET);
            gpu.Context.SetRenderTarget(view);
            gpu.Context.ClearRenderTarget(view, 1f, 0.5f, 0.25f, 1f);
            gpu.Context.ResetRenderTargets();
            gpu.Context.CopyTexture(target, staging);
            gpu.Context.WaitForIdle();

            using var mapped = gpu.Context.MapTextureForRead(staging);
            var pixel = mapped.GetRow(0, 4);
            byte r = pixel[0], g = pixel[1], b = pixel[2], a = pixel[3];

            bool ok = Near(r, 255) && Near(g, 128) && Near(b, 64) && a == 255;
            return ok
                ? $"Headless clear: OK, pixel RGBA = ({r}, {g}, {b}, {a})"
                : $"Headless clear: FAILED - pixel RGBA = ({r}, {g}, {b}, {a}), expected about (255, 128, 64, 255)";
        }
        catch (Exception e)
        {
            return "Headless clear: FAILED - " + e.Message;
        }
    }

    private static bool Near(byte actual, int expected) => Math.Abs(actual - expected) <= 1;
}
