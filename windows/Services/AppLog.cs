using System.Text;

namespace AIUsage.Windows.Services;

internal static class AppLog
{
    private const long MaxLogBytes = 1024 * 1024;
    private static readonly object Gate = new();
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AI Usage", "logs", "app.log");

    public static void Info(string message) => Write("INFO", message);

    public static void Error(string context, Exception error) =>
        Write("ERROR", $"{context}: {error.GetType().Name}: {error.Message}");

    private static void Write(string level, string message)
    {
        lock (Gate)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
                if (File.Exists(LogPath) && new FileInfo(LogPath).Length > MaxLogBytes)
                    File.Move(LogPath, LogPath + ".1", true);
                var line = $"{DateTimeOffset.Now:O} [{level}] {message}{Environment.NewLine}";
                File.AppendAllText(LogPath, line, Encoding.UTF8);
            }
            catch { }
        }
    }
}
