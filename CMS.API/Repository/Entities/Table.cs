using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Repository.Entities.Common;

namespace CMS.Repository.Entities;

public sealed class Table: AuditableEntity<int>
{
    [Required]
    public int RestaurantId { get; set; }
    [Required]
    [MaxLength(70)]
    public string TableName { get; set; } = string.Empty;
    [Required]
    public int TableCapacity { get; set; }
    public bool IsAvailable { get; set; } = true;
    [ForeignKey("RestaurantId")]
    public Restaurant Restaurant { get; set; } = null!;
}
