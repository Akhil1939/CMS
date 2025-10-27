using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.Rating;

public sealed class RatingDTO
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
}
