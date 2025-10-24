using System.ComponentModel.DataAnnotations.Schema;
using CMS.Repository.Entities.Common;

namespace CMS.Repository.Entities;

[Table("OrderItem")]
public sealed class OrderItem: AuditableEntity<int>
{
    public int OrderId { get; set; }
    public int MenuItemId { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string? Notes { get; set; } 
    [ForeignKey("OrderId")]
    public Order Order { get; set; } = null!;
    [ForeignKey("MenuItemId")]
    public MenuItem MenuItem { get; set; } = null!;
}
