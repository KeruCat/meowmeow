using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diligent;

namespace DiligentNet;

public enum LogSeverity
{
    Info,
    Warning,
    Error,
    FatalError,
}

/// <summary>Messages Diligent writes: validation errors, creation failures, warnings.</summary>
public static unsafe class DiligentLog
{
    private const int MaxRemembered = 12;
    private static readonly object s_lock = new();
    private static readonly Queue<string> s_recentErrors = new();

    /// <summary>Raised for every message. May be raised from any thread.</summary>
    public static event Action<LogSeverity, string>? Message;

    internal static void Attach(IEngineFactory* factory)
    {
        factory->pVtbl->EngineFactory.SetMessageCallback(factory, &OnMessage);
    }

    /// <summary>The latest error messages, oldest first. Used to explain why something failed.</summary>
    internal static string RecentErrors()
    {
        lock (s_lock)
            return string.Join('\n', s_recentErrors);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnMessage(DEBUG_MESSAGE_SEVERITY severity, sbyte* message, sbyte* function, sbyte* file, int line)
    {
        try
        {
            var text = Marshal.PtrToStringUTF8((nint)message) ?? "";
            var level = (LogSeverity)(int)severity;

            if (level >= LogSeverity.Error)
            {
                lock (s_lock)
                {
                    s_recentErrors.Enqueue(text);
                    while (s_recentErrors.Count > MaxRemembered) s_recentErrors.Dequeue();
                }
            }

            Message?.Invoke(level, text);
        }
        catch
        {
            // An exception must never cross into native code.
        }
    }
}
