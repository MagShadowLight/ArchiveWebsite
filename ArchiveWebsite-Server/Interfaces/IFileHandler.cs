using ArchiveWebsite_Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace ArchiveWebsite_Server.Interfaces;

public interface IFileHandler
{
    public IActionResult ServeFile(SoftwareVersion version);
    public IActionResult ServeFile(VersionFile file, string type);
    public IActionResult PhysicalServeFile(string path, string name);
}