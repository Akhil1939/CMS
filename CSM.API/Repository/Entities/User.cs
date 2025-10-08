using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CSM.Repository.Entities.Common;

namespace CSM.Repository.Entities;

[Table("Users")]
public class User : AuditableEntity<int>
{
    [Required]
    public int RoleId { get; set; }
    public int? RestaurantId { get; set; }
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    public string? Phone { get; set; }
    [ForeignKey("RoleId")]
    public Role Role { get; set; } = null!;
    [ForeignKey("RestaurantId")]
    public Restaurant? Restaurant { get; set; }
}
