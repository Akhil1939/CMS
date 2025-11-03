using System.ComponentModel.DataAnnotations;

namespace CMS.Service.DTOs.OrderItem;

public class OrderItemDTO
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    [Required(ErrorMessage = "Menu item id is required")]
    public int MenuItemId { get; set; }
    public string? MenuItemName { get; set; }
    [Required(ErrorMessage = "Price is required")]
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string? Notes { get; set; }
}
