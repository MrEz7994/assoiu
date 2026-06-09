namespace Seminar6;

public sealed class FileLogger : ILogger
{
    private readonly string _path;

    public FileLogger(string path)
    {
        _path = path;
    }

    public void Log(string message)
    {
        File.AppendAllText(_path, $"{DateTime.Now:u}: {message}{Environment.NewLine}");
    }
}
