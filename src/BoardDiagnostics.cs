// 261203_code
// 261203_documentation

namespace QueenOfTheDarkness;

/// <summary>
/// Says what the window and the board are doing on the error stream, when the environment variable
/// <c>QOTD_DIAGNOSTICS</c> is set to anything. For finding out why a board does not fit a window; off by default.
/// </summary>
internal static class BoardDiagnostics
{
    private static readonly bool Enabled = Environment.GetEnvironmentVariable("QOTD_DIAGNOSTICS") is { Length: > 0 };

    /// <summary>Writes a line, if diagnostics are on.</summary>
    /// <param name="message">What to say.</param>
    public static void Say(string message)
    {
        if (Enabled)
            Console.Error.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] {message}");
    }
}
