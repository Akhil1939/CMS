using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CMS.Service.DTOs.Menu;

public sealed class     MenuItemListDTO
{
    public int MenuId { get; set; }
    [Required]
    public int RestaurantId { get; set; }
    [Required]
    public string MenuName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public List<MenuItemDTO> MenuItems { get; set; } = [];
}

public sealed class MenuItemDTO
{
    public int MenuItemId { get; set; }
    [Required]
    public int MenuId { get; set; }
    [Required]
    public string MenuName { get; set; } = string.Empty;
    public string? MenuDesc { get; set; }
    [Required]
    public decimal Price { get; set; }
    public string? MenuImgLink { get; set; }
    public IFormFile? ImgUrl { get; set; }
    public bool IsActive { get; set; }
    public decimal AvgRating { get; set; }
}   
