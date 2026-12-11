using ArchiveWebsite_Server.Interfaces;

namespace ArchiveWebsite_Server.Services;

public class Logger : ILoggers
{
    private readonly string _path;
    
    public Logger(string path = "Logs/test.log")
    {
        _path = path;
    }

    public void Log(string message)
    {
        using (var stream = new FileStream(_path, FileMode.Append, FileAccess.Write))
        {
            using (var writer = new StreamWriter(stream))
            {
                writer.WriteLine($"Log: {message}");
            }
        }
    }

    public void Warn(string message)
    {
        using (var stream = new FileStream(_path, FileMode.Append, FileAccess.Write))
        {
            using (var writer = new StreamWriter(stream))
            {
                writer.WriteLine($"Warning: {message}");
            }
        }
    }

    public void Error(string message)
    {
        using (var stream = new FileStream(_path, FileMode.Append, FileAccess.Write))
        {
            using (var writer = new StreamWriter(stream))
            {
                writer.WriteLine($"Error: {message}");
            }
        }
    }
}