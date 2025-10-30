using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.Rating;

public sealed record RatingDTO
{
    [Required(ErrorMessage = "Menu item id is required")]
    public int MenuItemId { get; set; }

    [Required(ErrorMessage = "Ratting is required")]
    [Range(1, 5, ErrorMessage = "Ratting should be between 1 to 5")]
    public decimal Score { get; set; }

    [MaxLength(200, ErrorMessage = "Comment should not be greater then 200")]
    public string? Comment { get; set; }

    [MaxLength(70, ErrorMessage = "Customer name cannot be greater then 70")]
    public string? CustomerName { get; set; }
    
    [MaxLength(100, ErrorMessage = "Customer email can not be greater then 100")]
    public string? CustomerEmail { get; set; }
}
