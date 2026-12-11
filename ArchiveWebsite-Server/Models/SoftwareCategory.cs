using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArchiveWebsite_Server.Models;

public class SoftwareCategory
{
    [ForeignKey(nameof(Software))]
    [Required]
    public Guid SoftwareId { get; set; }
    [ForeignKey(nameof(Category))]
    [Required]
    public Guid CategoryId { get; set; }

    public virtual Category Category { get; set; } = null!;
    public virtual Software Software { get; set; } = null!;
}