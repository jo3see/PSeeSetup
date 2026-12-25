namespace PCSetup.Services;

public static class ComputerNameService
{
    public static string? Normalize(string? input, string current)
    {
        var name = input?.Trim();
        if (string.IsNullOrEmpty(name) || name.Equals(current, StringComparison.OrdinalIgnoreCase)) return null;
        if (name.Length > 15 || name[0] == '-' || name[^1] == '-' || !name.Any(char.IsAsciiLetter)
            || name.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-'))
            throw new ArgumentException("Use 1–15 letters, digits or hyphens, with at least one letter. A hyphen cannot be first or last.");
        return name.ToUpperInvariant();
    }

    public static async Task QueueAsync(string input, ProcessRunner runner, CancellationToken token)
    {
        var name = Normalize(input, Environment.MachineName);
        if (name is null) return;
        var shell = Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe");
        var result = await runner.RunAsync(shell, ["-NoProfile", "-NonInteractive", "-Command",
            $"Rename-Computer -NewName '{name}' -Force -ErrorAction Stop"], TimeSpan.FromMinutes(1), token).ConfigureAwait(false);
        if (result.ExitCode != 0)
            throw new InvalidOperationException($"Windows could not rename this PC to {name}. {result.StandardError}");
    }
}
