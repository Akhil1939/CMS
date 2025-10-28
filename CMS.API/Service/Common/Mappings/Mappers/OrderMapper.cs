using CMS.Repository.Entities;
using CMS.Service.DTOs.Order;
using Riok.Mapperly.Abstractions;

namespace Service.Common.Mappings;

public partial class MapperlyMapper
{
    [MapProperty(nameof(AddOrderDTO.OrderId), nameof(Order.Id))]
    [MapProperty(nameof(AddOrderDTO.TableId), nameof(Order.TableId))]
    [MapProperty(nameof(AddOrderDTO.TotalAmount), nameof(Order.TotalAmount))]
    [MapProperty(nameof(AddOrderDTO.IsComplete), nameof(Order.IsComplete))]
    public static partial Order MapAddOrderDTOToOrder(AddOrderDTO dto);

    [MapProperty(nameof(Order.Id), nameof(AddOrderDTO.OrderId))]
    [MapProperty(nameof(Order.TableId), nameof(AddOrderDTO.TableId))]
    [MapProperty(nameof(Order.TotalAmount), nameof(AddOrderDTO.TotalAmount))]
    [MapProperty(nameof(Order.IsComplete), nameof(AddOrderDTO.IsComplete))]
    public static partial AddOrderDTO MapOrderToAddOrderDTO(Order order);

    public static partial IEnumerable<AddOrderDTO> MapOrderToAddOrderDTO(IEnumerable<Order> order);   

    [MapProperty(nameof(Order.Id), nameof(BillDTO.OrderId))]
    [MapProperty(nameof(Order.Table.TableName), nameof(BillDTO.TableName))]
    [MapProperty(nameof(Order.TotalAmount), nameof(BillDTO.TotalAmount))]
    [MapProperty(nameof(Order.CustomerOrder.CustomerName), nameof(BillDTO.CustomerName))]
    [MapProperty(nameof(Order.CustomerOrder.CustomerEmail), nameof(BillDTO.CustomerEmail))]
    [MapProperty(nameof(Order.CustomerOrder.CustomerPhoneNo), nameof(BillDTO.CustomerPhoneNo))]
    [MapProperty(nameof(Order.OrderItems), nameof(BillDTO.OrderItems))]
    public static partial BillDTO MapOrderToBillDTO(Order order); 
}


