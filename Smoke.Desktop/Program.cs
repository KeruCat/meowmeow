using System.Runtime.InteropServices;
using DiligentNet.Native;

Console.WriteLine($"{RuntimeInformation.OSDescription} / {RuntimeInformation.ProcessArchitecture}");

var failed = false;
foreach (var backend in EngineFactoryProbe.AvailableBackends())
{
    var result = EngineFactoryProbe.Probe(backend);
    Console.WriteLine(result);
    failed |= !result.Ok;
}

var defaults = DefaultsProbe.Check();
Console.WriteLine(defaults);
failed |= defaults.Contains("FAILED");

var headless = DiligentNet.SelfTest.RunHeadlessClear();
Console.WriteLine(headless);
failed |= headless.Contains("FAILED");

return failed ? 1 : 0;
