using CMS.Service.DTOs.OrderItem;

namespace CMS.Service.DTOs.Order;

public sealed class AddOrderDTO
{
    public int OrderId { get; set; }
    public int TableId { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsComplete { get; set; } = false;
    public List<int> DeleteOrderItemIds { get; set; } = [];
    public IEnumerable<OrderItemDTO> OrderItems { get; set; } = [];
}
