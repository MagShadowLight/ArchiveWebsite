using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ArchiveWebsite_Server.Enums;

namespace ArchiveWebsite_Server.Models;

public class VersionFile
{
    public Guid Id { get; set; }
    [StringLength(100)]
    public string FileName { get; set; } = "";
    [StringLength(500)]
    public string FilePath { get; set; } = "";
    public long FileSize { get; set; }
    [StringLength(500)]
    public string CheckSumPath { get; set; } = "";
    public Platform Platform { get; set; }
    // Reference to Version
    [ForeignKey(nameof(SoftwareVersion.Id))]
    public Guid SoftwareVersionId { get; set; }
    public SoftwareVersion? SoftwareVersion { get; set; }
}