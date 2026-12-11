using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArchiveWebsite_Server.Models;

public class SoftwareVersion
{
    public Guid Id { get; set; }
    [Required]
    [StringLength(20)]
    public string VersionNumber { get; set; } = ""; 
    public string ReleaseNote { get; set; } = "";
    [StringLength(500)]
    public string ReleaseNotePath { get; set; } = "";
    public DateTime ReleaseDate { get; set; }
    public DateTime CreatedAt { get; set; }
    // Reference to Software
    [ForeignKey(nameof(Software))]
    public Guid SoftwareId { get; set; }
    public Software? Software { get; set; }
    // Reference to File
    public ICollection<VersionFile> Files { get; set; } = new List<VersionFile>();
}