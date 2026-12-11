using System.ComponentModel.DataAnnotations;

namespace ArchiveWebsite_Server.Models;

public class Software
{
    public Guid Id { get; set; }
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [StringLength(100)]
    public string Slug { get; set; } = string.Empty;
    [StringLength(200)]
    public string ShortDescription { get; set; } = string.Empty;
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;
    [StringLength(200)]
    public string SourceCodeUrl { get; set; } = string.Empty;
    [StringLength(10)]
    public string License { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    // Reference to Version
    public ICollection<SoftwareVersion> Versions { get; set; } = new List<SoftwareVersion>();
    // Reference to Screenshot
    public Screenshot? Screenshot { get; set; }
    // Reference to SoftwareCategory
    public List<SoftwareCategory> SoftwareCategories { get; set; } = new();
}