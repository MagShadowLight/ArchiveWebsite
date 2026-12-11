namespace ArchiveWebsite_Server.Interfaces;

public interface ILoggers
{
    public void Log(string message);
    public void Warn(string message);
    public void Error(string message);
}