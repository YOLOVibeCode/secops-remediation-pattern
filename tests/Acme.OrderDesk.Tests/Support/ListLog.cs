namespace Acme.OrderDesk.Tests;

/// <summary>A log that keeps what it was told, so a test can read it.</summary>
internal sealed class ListLog : ILog
{
    public List<string> Lines { get; } = [];

    public void Info(string message) => Lines.Add(message);
}
