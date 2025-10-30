using CMS.Service.DTOs.OrderItem;

namespace CMS.Service.DTOs.Order;

public sealed class BillDTO
{
    public int OrderId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhoneNo { get; set; } = string.Empty;
    public IEnumerable<OrderItemDTO> OrderItems { get; set; } = [];
    public bool IsDiscount { get; set; } = false;
    public decimal DiscountPrecentage { get; set; }
}
