using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Repository.Entities.Common;

namespace CMS.Repository.Entities;

[Table("Rating")]
public sealed class Rating: AuditableEntity<int>
{
    [Required]
    public int MenuItemId { get; set; }

    [Required]
    [Range(1,5)]
    public decimal Score { get; set; }

    [MaxLength(200)]
    public string? Comment { get; set; }
    [MaxLength(70)]
    public string? CustomerName { get; set; }
    [MaxLength(100)]
    public string? CustomerEmail { get; set; }

    [ForeignKey("MenuItemId")]
    public MenuItem MenuItem { get; set; } = null!;
}
