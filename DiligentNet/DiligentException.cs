namespace DiligentNet;

/// <summary>An operation failed inside Diligent. The message includes the latest errors Diligent reported.</summary>
public sealed class DiligentException : Exception
{
    public DiligentException(string message) : base(message) { }

    internal static DiligentException Failed(string what)
    {
        var details = DiligentLog.RecentErrors();
        return new DiligentException(details.Length == 0
            ? what
            : $"{what}\nDiligent reported:\n{details}");
    }
}
