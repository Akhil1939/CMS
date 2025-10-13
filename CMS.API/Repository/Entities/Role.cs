using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Repository.Entities.Common;

namespace CMS.Repository.Entities;

[Table("Roles")]
public sealed class Role: Entity<int>
{
    [Required]
    [MaxLength(50)]
    public string RoleName { get; set; } = string.Empty;
    public ICollection<User> Users { get; set; } = [];
}
