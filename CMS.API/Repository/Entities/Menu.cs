using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Repository.Entities.Common;

namespace CMS.Repository.Entities;

[Table("Menus")]
public sealed class Menu: AuditableEntity<int>
{
    [Required]
    public int RestaurantId { get; set; }
    [Required]
    [MaxLength(50)]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    [ForeignKey("RestaurantId")]
    public Restaurant Restaurant { get; set; } = null!;
    public bool IsActive { get; set; } = false;
    public ICollection<MenuItem> MenuItems { get; set; } = [];
}
