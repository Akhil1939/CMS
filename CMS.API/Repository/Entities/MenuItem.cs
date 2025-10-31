using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Repository.Entities.Common;

namespace CMS.Repository.Entities;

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
    [MaxLength(300)]
    public string? ImageURL { get; set; }
    public bool IsActive { get; set; } = false;
    [ForeignKey("MenuId")]
    public Menu Menu { get; set; } = null!;
    public ICollection<Rating> Rattings { get; set; } = [];
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}
