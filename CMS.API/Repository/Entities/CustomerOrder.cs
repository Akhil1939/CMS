using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Repository.Entities.Common;

namespace CMS.Repository.Entities;

[Table("CustomerOrder")]
public class CustomerOrder: AuditableEntity<int>
{
    [Required]
    [MaxLength(70)]
    public string CustomerName { get; set; } = string.Empty;
    [Required]
    public string CustomerPhoneNo { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string CustomerEmail { get; set; } = string.Empty;
    public int? OrderId { get; set; }
    [Required]
    public string OTP { get; set; } = string.Empty;
    [Required]
    public bool IsApplied { get; set; } = false;
    [ForeignKey("OrderId")]
    public Order? Order { get; set; }
}
