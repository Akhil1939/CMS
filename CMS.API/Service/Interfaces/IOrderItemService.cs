using CMS.Repository.Entities;
using CMS.Service.DTOs.OrderItem;

namespace CMS.Service.Interfaces;

public interface IOrderItemService: IGenericService<OrderItem, OrderItemDTO>
{
    Task AddOrderItemsAsync(IEnumerable<OrderItem> dtos, CancellationToken cancellationToken);
    Task DeleteOrderItemsAsync(List<int> orderItemIds, CancellationToken cancellationToken);
    Task DeleteOrderItemByTableId(int tableId, CancellationToken cancellationToken);
}
