namespace DiligentNet;

public sealed class DeviceOptions
{
    /// <summary>Turns on the Vulkan validation layers (needs the Vulkan SDK; ignored when it is missing).</summary>
    public bool EnableValidation { get; init; }

    /// <summary>Which GPU to use; null = Diligent chooses the best one.</summary>
    public uint? AdapterId { get; init; }
}
