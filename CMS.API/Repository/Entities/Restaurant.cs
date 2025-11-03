using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Repository.Entities.Common;

namespace CMS.Repository.Entities;

[Table("Restaurants")]
public sealed class Restaurant: AuditableEntity<int>
{
    public int OwnerId { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(200)]
    public string? Description { get; set; }
    [MaxLength(300)]
    public string LogoURL { get; set; } = string.Empty;
    [ForeignKey("OwnerId")]
    public User Owner { get; set; } = null!;
    public ICollection<Menu> Menus { get; set; } = [];
    public ICollection<Table> Tables { get; set; } = [];
}
