using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CMS.Service.DTOs.Menu;

public sealed record MenuItemListDTO
{
    public int MenuId { get; set; }
    [Required(ErrorMessage = "Restaurant Id is required")]
    public int RestaurantId { get; set; }
    [Required(ErrorMessage = "Menu name is required")]
    [MaxLength(50, ErrorMessage = "Menu name cannot be more then 50")]
    public string MenuName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public List<MenuItemDTO> MenuItems { get; set; } = [];
}

public sealed record MenuItemDTO
{
    public int MenuItemId { get; set; }
    [Required(ErrorMessage = "Menu id is required")]
    public int MenuId { get; set; }
    [Required(ErrorMessage = "Menu item name is required")]
    [MaxLength(100, ErrorMessage = "Menu item name cannot be more then 100")]
    public string MenuName { get; set; } = string.Empty;
    [MaxLength(200, ErrorMessage = "Menu description cannot be more then 200")]
    public string? MenuDesc { get; set; }
    [Required(ErrorMessage = "Price is required")]
    public decimal Price { get; set; }
    public string? MenuImgLink { get; set; }
    public IFormFile? ImgUrl { get; set; }
    public bool IsActive { get; set; }
    public decimal AvgRating { get; set; }
}   

public sealed record MenuItemExcelDTO
{
    public int MenuItemId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public string MenuItemName { get; set; } = string.Empty;
    public string? MenuItemDesc { get; set; }
    public decimal Price { get; set; }
}
