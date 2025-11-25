using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Repository.Entities.Common;

namespace CMS.Repository.Entities;

public class BookedTable: AuditableEntity<int>
{
    [Required]
    [MaxLength(70)]
    public string CustomerName { get; set; } = string.Empty;
    [Required]
    public string CustomerPhoneNo { get; set; } = string.Empty;
    [Required]
    public string CustomerEmail { get; set; } = string.Empty;
    [Required]
    public int? TableId { get; set; }
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
    [Required]
    public DateOnly BookingDate { get; set; }
    [ForeignKey("TableId")]
    public Table? Table { get; set; } = null!;
}
