using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.OrderItem;
using CMS.Service.Interfaces;

namespace CMS.Service.Implementations;

public class OrderItemService(IOrderItemRepository repository):GenericService<OrderItem, OrderItemDTO>(repository) , IOrderItemService
{
    #region AddOrderItemsAsync
    public async Task AddOrderItemsAsync(IEnumerable<OrderItem> dtos, CancellationToken cancellationToken)
    {
        IEnumerable<OrderItem> newAddOrderItem = dtos.Where(e => e.Id == 0);
        IEnumerable<OrderItem> updateDtos = dtos.Where(e => e.Id != 0).ToList();
        await AddRangeAsync(newAddOrderItem, false, cancellationToken);
        if(updateDtos.Any())
        {
            List<int> idsToUpdate = updateDtos.Where(e => e.Id != 0).Select(e => e.Id).ToList();
            IEnumerable<OrderItem> itemsFromDb = await GetAllAsync(
                new Filters<OrderItem>()
                {
                    Filter = x => idsToUpdate.Contains(x.Id)
                },
                cancellationToken
            );

            IEnumerable<OrderItem> itemsToUpdate = itemsFromDb
                .Where(dbItem =>
                {
                    var dto = updateDtos.First(d => d.Id == dbItem.Id);
                    return dbItem.Quantity != dto.Quantity; 
                })
                .ToList();

            foreach (OrderItem? dbItem in itemsToUpdate)
            {
                OrderItem dto = updateDtos.First(d => d.Id == dbItem.Id);
                dbItem.Quantity = dto.Quantity;
            }

            await UpdateRangeAsync(itemsToUpdate, false, cancellationToken);
        }
        
    }
    #endregion

    #region DeleteOrderItemsAsync
    public async Task DeleteOrderItemsAsync(List<int> orderItemIds, CancellationToken cancellationToken)
    {
        IEnumerable<OrderItem> orderItems = await GetAllAsync(new Filters<OrderItem>() {
            Filter = x => orderItemIds.Contains(x.Id) 
        }, cancellationToken);

        await RemoveRangeAsync(orderItems, false, cancellationToken);
    }
    #endregion

    #region DeleteOrderItemByTableId
    public async Task DeleteOrderItemByTableId(int tableId, CancellationToken cancellationToken)
    {
        await RemoveRangeAsync(new Filters<OrderItem>() {
            Filter = x => x.Order.TableId == tableId
        }, cancellationToken);
    }
    #endregion
}
