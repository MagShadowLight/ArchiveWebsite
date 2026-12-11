using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArchiveWebsite_Server.Models;

public class Category
{
    public Guid Id { get; set; }
    [StringLength(100)]
    [Required]
    public string Name { get; set; } = string.Empty;
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;
    [MaxLength(7)]
    public string BackgroundColor { get; set; } = string.Empty;
    [MaxLength(7)]
    public string TextColor { get; set; } = string.Empty;
    [ForeignKey(nameof(Category))]
    public Guid? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }
    // Reference to SoftwareCategory
    public List<SoftwareCategory>? SoftwareCategories { get; set; } = new();
}