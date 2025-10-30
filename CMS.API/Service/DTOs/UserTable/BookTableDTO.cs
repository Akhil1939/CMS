using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.UserTable;

public sealed record BookTableDTO
{
    [Required(ErrorMessage = "Restaurant id is required")]
    public int RestaurantId { get; set; }
    [Required(ErrorMessage = "Customer name is required")]
    [MaxLength(70, ErrorMessage = "Customer name cannot be greater then 70")]
    public string CustomerName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Customer phone no. is required")]
    public string CustomerPhoneNo { get; set; } = string.Empty;
    [Required(ErrorMessage = "Customer email is required")]
    public string CustomerEmail { get; set; } = string.Empty;
    [Required(ErrorMessage = "Start time is required")]
    public TimeOnly StartTime { get; set; }
    [Required(ErrorMessage = "End time is required")]
    public TimeOnly EndTime { get; set; }
    [Required(ErrorMessage = "Booking date is required")]
    public DateOnly Bookingdate { get; set; }
    [Required(ErrorMessage = "Table id is required")]
    public int TableId { get; set; }
}
