using System.Net;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Order;
using CMS.Service.DTOs.OrderItem;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;

public class OrderService(IOrderRepository repository, IOrderItemService orderItemService, ICustomerOrderService customerOrderService):GenericService<Order, AddOrderDTO>(repository) , IOrderService
{
    #region AddOrder
    public async Task<ApiResponse> AddOrderAsync([FromBody] AddOrderDTO dto, int customerOrderId, CancellationToken cancellationToken)
    {
        if(dto.OrderId == 0)
        {
            Order order = MapperlyMapper.Map<AddOrderDTO, Order>(dto);
            order.CreatedDate = DateTime.UtcNow;
            order.OrderDate = DateTime.UtcNow;
            order = await AddAsyncWithId(order, false, cancellationToken);
            if(order is not null)
            {
                await customerOrderService.AddOrderIdToCustomerOrder(customerOrderId, order.Id, cancellationToken);
                return new ApiResponse(){
                    Success = true,
                    StatusCode = (int)HttpStatusCode.OK,
                    Message = "Order placed successfully"
                };
            }
            return new ApiResponse(){
                Success = false,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = "Error placing order"
            };
        }
        else 
        {
            Order? order = await GetFirstOrDefaultAsync(new Filters<Order>(){
                Filter = x => x.Id == dto.OrderId && x.CustomerOrder.Id == customerOrderId
            }, cancellationToken);

            if(order is not null)
            {
                order.ModifiedDate = DateTime.UtcNow;
                order.TotalAmount = dto.TotalAmount;
                await UpdateAsync(order, false, cancellationToken);
                await orderItemService.DeleteOrderItemsAsync(dto.DeleteOrderItemIds, cancellationToken);
                List<OrderItem> orderItems = MapperlyMapper.Map<OrderItemDTO, OrderItem>(dto.OrderItems).ToList();
                foreach (var item in orderItems)
                {
                    item.OrderId = order.Id;
                }
                await orderItemService.AddOrderItemsAsync(orderItems, cancellationToken);
                return new ApiResponse(){
                    Success = true,
                    StatusCode = (int)HttpStatusCode.OK,
                    Message = "Order edited successfully"
                };
            }
            order = await GetFirstOrDefaultAsync(new Filters<Order>(){
                Filter = x => x.Id == dto.OrderId
            }, cancellationToken);
            if(order != null && order.CustomerOrder != null){
                await customerOrderService.GenerateOTPById(order.CustomerOrder.Id, cancellationToken);
                return new ApiResponse(){
                    Success = false,
                    StatusCode = (int)HttpStatusCode.UpgradeRequired,
                    Message = "No such order exists",
                    Data = new { CustomerOrderId = order?.CustomerOrder.Id}
                };
            }
            return new ApiResponse(){
                Success = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Message = "No such order exists"
            };
        }
    }   
    #endregion

    #region GetOrderByTableId
    public async Task<ApiResponse> GetOrderByTableIdAsync(int tableId, CancellationToken cancellationToken)
    {
        Order? orders = await GetFirstOrDefaultAsync(new Filters<Order>() {
            Filter = x => x.TableId == tableId && !x.IsComplete,
            Select = x => new(){
                Id = x.Id,
                TableId = x.TableId,
                TotalAmount = x.TotalAmount,
                IsComplete = x.IsComplete,
                OrderItems = x.OrderItems.Select(oi => new OrderItem(){
                    Id = oi.Id,
                    OrderId = oi.OrderId,
                    MenuItemId = oi.MenuItemId,
                    Price = oi.Price,
                    Quantity = oi.Quantity,
                    Notes = oi.Notes,
                    MenuItem = new MenuItem()
                    {
                        Name = oi.MenuItem.Name
                    }
                }).ToList()
            }
        }, cancellationToken);
        
        if(orders is not null)
        {
            AddOrderDTO orderData = MapperlyMapper.Map<Order, AddOrderDTO>(orders);
            return new ApiResponse(){
                Success = true,
                StatusCode = (int)HttpStatusCode.OK,
                Message = "Order fetched successfully",
                Data = orderData
            };
        }
        return new ApiResponse(){
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Order fetched successfully"
        };
    }
    #endregion
}
