namespace DiligentNet.Native;

public readonly record struct ProbeResult(EngineBackend Backend, bool Ok, int ApiVersion, string? Error)
{
    public override string ToString() =>
        Ok ? $"{Backend}: OK, Diligent API version {ApiVersion}"
           : $"{Backend}: FAILED - {Error}";
}
