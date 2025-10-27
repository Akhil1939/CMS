using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.UserTable;

public sealed class BookTableDTO
{
    [Required]
    public int RestaurantId { get; set; }
    [Required]
    [MaxLength(70)]
    public string CustomerName { get; set; } = string.Empty;
    [Required]
    public string CustomerPhoneNo { get; set; } = string.Empty;
    [Required]
    public string CustomerEmail { get; set; } = string.Empty;
    [Required]
    public TimeOnly StartTime { get; set; }
    [Required]
    public TimeOnly EndTime { get; set; }
    [Required]
    public DateOnly Bookingdate { get; set; }
    [Required]
    public int TableId { get; set; }
}
