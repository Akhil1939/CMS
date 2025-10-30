using System.ComponentModel.DataAnnotations;
using CMS.Service.DTOs.OrderItem;

namespace CMS.Service.DTOs.Order;

public sealed class AddOrderDTO
{
    public int OrderId { get; set; }
    [Required(ErrorMessage = "Table id is required")]
    public int TableId { get; set; }
    [Required(ErrorMessage = "Total amount is required")]
    public decimal TotalAmount { get; set; }
    public bool IsComplete { get; set; } = false;
    public List<int> DeleteOrderItemIds { get; set; } = [];
    public IEnumerable<OrderItemDTO> OrderItems { get; set; } = [];
}
