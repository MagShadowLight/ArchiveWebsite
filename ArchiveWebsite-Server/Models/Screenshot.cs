using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArchiveWebsite_Server.Models;

public class Screenshot
{
    public Guid Id { get; set; }
    [ForeignKey(nameof(Software.Id))] 
    public Guid SoftwareId { get; set; }
    public virtual Software Software { get; set; } = null!;
    [StringLength(255)]
    [Required]
    public string Path { get; set; } = string.Empty;
    [MaxLength(500)]
    public string Alt { get; set; } = string.Empty;
}