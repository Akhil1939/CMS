using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CSM.Repository.Entities.Common;

namespace CSM.Repository.Entities;

[Table("MenuItem")]
public sealed class MenuItem: AuditableEntity<int>
{
    [Required]
    public int MenuId { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(200)]
    public string? Description { get; set; }
    [Required]
    public decimal Price { get; set; }
    [Required]
    [MaxLength(300)]
    public string? ImageURL { get; set; }
    [ForeignKey("MenuId")]
    public Menu Menu { get; set; } = null!;
}
