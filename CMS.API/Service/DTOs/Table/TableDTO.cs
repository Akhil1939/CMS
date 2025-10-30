using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CMS.Service.DTOs.Table;

public sealed record TableDTO
{
    public int TableId { get; set; }
    [Required(ErrorMessage = "Restaurant id is required")]
    public int RestaurantId { get; set; }
    [Required(ErrorMessage = "Table name is required")]
    [MaxLength(70, ErrorMessage = "Table name cannot be more then 70")]
    public string TableName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Table capacity is required")]
    public int TableCapacity { get; set; }
    public string? TableImageUrl { get; set; }
    public IFormFile? ImgUrl { get; set; }
    public bool IsAvailable { get; set; }
}
