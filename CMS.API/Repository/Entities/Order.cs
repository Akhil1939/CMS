using System.ComponentModel.DataAnnotations.Schema;
using CMS.Repository.Entities.Common;

namespace CMS.Repository.Entities;

[Table("Order")]
public sealed class Order: AuditableEntity<int>
{
    public int? TableId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsComplete { get; set; }
    [ForeignKey("TableId")]
    public Table? Table { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = [];
    public CustomerOrder CustomerOrder { get; set; } = null!;
}
