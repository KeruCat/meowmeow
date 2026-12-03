namespace DiligentNet.Native;

/// <summary>Smoke test: checks that default values from the C++ side arrive in C#.</summary>
public static class DefaultsProbe
{
    public static string Check()
    {
#if HAS_BINDINGS
        try
        {
            var info = Defaults.Of<global::Diligent.EngineCreateInfo>();
            int expected = global::Diligent.AbiCheck.ExpectedApiVersion;
            return info.EngineAPIVersion == expected
                ? $"Defaults: OK, EngineCreateInfo.EngineAPIVersion = {info.EngineAPIVersion}"
                : $"Defaults: FAILED - EngineAPIVersion is {info.EngineAPIVersion}, expected {expected}";
        }
        catch (Exception e)
        {
            return "Defaults: FAILED - " + e.Message;
        }
#else
        return "Defaults: skipped (no generated bindings yet)";
#endif
    }
}
