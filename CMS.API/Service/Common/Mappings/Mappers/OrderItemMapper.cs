using CMS.Repository.Entities;
using CMS.Service.DTOs.OrderItem;
using Riok.Mapperly.Abstractions;

namespace Service.Common.Mappings;

public partial class MapperlyMapper
{
    [MapProperty(nameof(OrderItemDTO.OrderItemId), nameof(OrderItem.Id))]
    [MapProperty(nameof(OrderItemDTO.OrderId), nameof(OrderItem.OrderId))]
    [MapProperty(nameof(OrderItemDTO.MenuItemId), nameof(OrderItem.MenuItemId))]
    [MapProperty(nameof(OrderItemDTO.Price), nameof(OrderItem.Price))]
    [MapProperty(nameof(OrderItemDTO.Quantity), nameof(OrderItem.Quantity))]
    [MapProperty(nameof(OrderItemDTO.Notes), nameof(OrderItem.Notes))]
    public static partial OrderItem MapOrderItemDTOToOrderItem(OrderItemDTO dto);
    public static partial IEnumerable<OrderItem> MapOrderItemDTOToOrderItem(IEnumerable<OrderItemDTO> dto);

    [MapProperty(nameof(OrderItem.Id), nameof(OrderItemDTO.OrderItemId))]
    [MapProperty(nameof(OrderItem.OrderId), nameof(OrderItemDTO.OrderId))]
    [MapProperty(nameof(OrderItem.MenuItemId), nameof(OrderItemDTO.MenuItemId))]
    [MapProperty(nameof(OrderItem.MenuItem.Name), nameof(OrderItemDTO.MenuItemName))]
    [MapProperty(nameof(OrderItem.Price), nameof(OrderItemDTO.Price))]
    [MapProperty(nameof(OrderItem.Quantity), nameof(OrderItemDTO.Quantity))]
    public static partial OrderItemDTO MapOrderItemToOrderItemDTO(OrderItem orderItem);
    public static partial IEnumerable<OrderItemDTO> MapOrderItemToOrderItemDTO(IEnumerable<OrderItem> orderItem);
}
