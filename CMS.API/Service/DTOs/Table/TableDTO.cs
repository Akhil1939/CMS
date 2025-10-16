using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CMS.Service.DTOs.Table;

public sealed class TableDTO
{
    public int TableId { get; set; }
    [Required]
    public int RestaurantId { get; set; }
    [Required]
    public string TableName { get; set; } = string.Empty;
    [Required]
    public int TableCapacity { get; set; }
    public string? TableImageUrl { get; set; }
    public IFormFile? ImgUrl { get; set; }
    public bool IsAvailable { get; set; }
}
