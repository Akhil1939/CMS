using System.Net;
using System.Text;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Order;
using CMS.Service.DTOs.OrderItem;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Service.Common.Mappings;
using static CMS.Common.Constants.Constant;

namespace CMS.Service.Implementations;

public class OrderService(IOrderRepository repository, IOrderItemService orderItemService, ICustomerOrderService customerOrderService, IWebHostEnvironment env, IEmailService emailService) : GenericService<Order, AddOrderDTO>(repository), IOrderService
{
    #region AddOrder
    public async Task<ApiResponse> AddOrderAsync([FromBody] AddOrderDTO dto, int customerOrderId, CancellationToken cancellationToken)
    {
        if (dto.OrderId == 0)
        {
            Order order = MapperlyMapper.Map<AddOrderDTO, Order>(dto);
            order.CreatedDate = DateTime.UtcNow;
            order.OrderDate = DateTime.UtcNow;
            order = await AddAsyncWithId(order, false, cancellationToken);
            if (order is not null)
            {
                await customerOrderService.AddOrderIdToCustomerOrder(customerOrderId, order.Id, cancellationToken);
                return new ApiResponse()
                {
                    Success = true,
                    StatusCode = (int)HttpStatusCode.OK,
                    Message = SuccessMessages.OrderPlaced
                };
            }
            return new ApiResponse()
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = ErrorMessages.ErrorOrder
            };
        }
        else
        {
            Order order = await GetFirstOrDefaultAsync(new Filters<Order>()
                {Filter = x => x.Id == dto.OrderId && x.CustomerOrder.Id == customerOrderId}
                , cancellationToken) ?? throw new NullReferenceException(ErrorMessages.NoOrderExists);

            await UpdateAsync(new Filters<Order>() {
                Filter = x => x.Id == dto.OrderId && x.CustomerOrder.Id == customerOrderId,
                UpdateExpression = SetPropertyCalls => SetPropertyCalls
                    .SetProperty(o => o.ModifiedDate, DateTime.UtcNow)
                    .SetProperty(o => o.TotalAmount, dto.TotalAmount)
            }, cancellationToken);
            await orderItemService.DeleteOrderItemsAsync(dto.DeleteOrderItemIds, cancellationToken);
            List<OrderItem> orderItems = MapperlyMapper.Map<OrderItemDTO, OrderItem>(dto.OrderItems).ToList();
            foreach (var item in orderItems)
            {
                item.OrderId = order.Id;
            }
            await orderItemService.AddOrderItemsAsync(orderItems, cancellationToken);
            return new ApiResponse()
            {
                Success = true,
                StatusCode = (int)HttpStatusCode.OK,
                Message = SuccessMessages.OrderEdited
            };
        }
    }
    #endregion

    #region GetOrderByTableId
    public async Task<ApiResponse> GetOrderByTableIdAsync(int tableId, CancellationToken cancellationToken)
    {
        Order? orders = await GetFirstOrDefaultAsync(new Filters<Order>()
        {
            Filter = x => x.TableId == tableId && !x.IsComplete,
            Select = x => new()
            {
                Id = x.Id,
                TableId = x.TableId,
                TotalAmount = x.TotalAmount,
                IsComplete = x.IsComplete,
                OrderItems = x.OrderItems.Select(oi => new OrderItem()
                {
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

        if (orders is not null)
        {
            AddOrderDTO orderData = MapperlyMapper.Map<Order, AddOrderDTO>(orders);
            return new ApiResponse()
            {
                Success = true,
                StatusCode = (int)HttpStatusCode.OK,
                Message = "Order fetched successfully",
                Data = orderData
            };
        }
        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Order fetched successfully"
        };
    }
    #endregion

    #region GetOrderByOrderId
    public async Task<ApiResponse> GetOrderByOrderId(int orderId, CancellationToken cancellationToken)
    {
        Order order = await GetFirstOrDefaultAsync(new Filters<Order>()
        {
            Filter = x => x.Id == orderId,
            Select = x => new()
            {
                Id = x.Id,
                Table = new Table()
                {
                    TableName = x.Table.TableName
                },
                TotalAmount = x.TotalAmount,
                OrderItems = x.OrderItems.Select(oi => new OrderItem()
                {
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
                }).ToList(),
                CustomerOrder = new CustomerOrder()
                {
                    CustomerName = x.CustomerOrder.CustomerName,
                    CustomerEmail = x.CustomerOrder.CustomerEmail,
                    CustomerPhoneNo = x.CustomerOrder.CustomerPhoneNo
                }
            }
        }, cancellationToken) ?? throw new NullReferenceException(ErrorMessages.NoOrderExists);

        BillDTO billDTO = MapperlyMapper.Map<Order, BillDTO>(order);
        bool checkDiscount = await customerOrderService.CheckIsDiscountApplicable(order.CustomerOrder.CustomerEmail, cancellationToken);
        if (checkDiscount)
        {
            billDTO.IsDiscount = true;
            billDTO.DiscountPrecentage = 10;
        }
        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Order details fetched successfully",
            Data = billDTO
        };
    }
    #endregion

    #region SendBillEmailAsync
    public async Task<ApiResponse> SendBillEmailAsync(int orderId, CancellationToken cancellationToken)
    {
        ApiResponse response = await GetOrderByOrderId(orderId, cancellationToken);
        BillDTO dto = (BillDTO)response.Data!;
        string emailTemplatePath = Path.Combine(env.WebRootPath, "EmailTemplets", "BillEmailTemplate.html");
        string messageTemplate = await File.ReadAllTextAsync(emailTemplatePath);
        string htmlBody = messageTemplate
            .Replace("{CustomerName}", dto.CustomerName)
            .Replace("{CustomerPhoneNo}", dto.CustomerPhoneNo)
            .Replace("{OrderId}", dto.OrderId.ToString())
            .Replace("{TableName}", dto.TableName)
            .Replace("{TotalAmount}", dto.TotalAmount.ToString("C"))
            .Replace("{OrderItems}", GenerateOrderItemsHtml(dto.OrderItems))
            .Replace("{DiscountedAmmount}", GenerateDiscountSectionHtml(dto));

        await emailService.SendAsyncEmail(dto.CustomerEmail, "Bill Details", htmlBody);
        return new ApiResponse()
        {
            StatusCode = (int)HttpStatusCode.OK,
            Success = true,
            Message = "Email sent succcessfully"
        };
    }

    private static string GenerateOrderItemsHtml(IEnumerable<OrderItemDTO> orderItems)
    {
        var sb = new StringBuilder();

        foreach (var item in orderItems)
        {
            sb.AppendLine($@"
                <tr>
                    <td style='padding: 8px; border-bottom: 1px solid #ddd; padding: 10px; border-bottom: 1px solid #ddd;'>{item.MenuItemName}</td>
                    <td style='padding: 8px; border-bottom: 1px solid #ddd; text-align: center; padding: 10px; border-bottom: 1px solid #ddd;'>{item.Quantity}</td>
                    <td style='padding: 8px; border-bottom: 1px solid #ddd; text-align: right; padding: 10px; border-bottom: 1px solid #ddd;'>{item.Price.ToString("C")}</td>
                    <td style='padding: 8px; border-bottom: 1px solid #ddd; text-align: right; padding: 10px; border-bottom: 1px solid #ddd;'>{(item.Quantity * item.Price).ToString("C")}</td>
                </tr>");
        }

        return sb.ToString();
    }

    private static string GenerateDiscountSectionHtml(BillDTO dto)
    {
        if (!dto.IsDiscount)
        {
            return string.Empty;
        }

        decimal discountedAmmount = dto.TotalAmount - (dto.TotalAmount * (dto.DiscountPrecentage / 100));

        var sb = new StringBuilder();
        sb.Append($@"
            <div class='total-section' style='background: #ecf0f1; padding: 15px; border-radius: 5px; text-align: right; font-size: 18px; font-weight: bold;'>
                Discounted Amount: {discountedAmmount}
            </div>");

        return sb.ToString();
    }
    #endregion

    #region MarkAsPaidAsync
    public async Task<ApiResponse> MarkAsPaidAsync(int orderId, bool isDiscount, decimal totalAmount, CancellationToken cancellationToken)
    {
        Order order = await GetFirstOrDefaultAsync(new Filters<Order>
        {
            Filter = x => x.Id == orderId && !x.IsComplete,
            IncludeExpressions = [x => x.CustomerOrder]
        }, cancellationToken) ?? throw new NullReferenceException(ErrorMessages.NoOrderExists);
        if (isDiscount)
        {
            await customerOrderService.MarkCustomerOrderIsApplied(order.CustomerOrder.CustomerEmail, cancellationToken);
        }
        // order.IsComplete = true;
        // order.TotalAmount = isDiscount ? totalAmount : order.TotalAmount;
        await UpdateAsync(new Filters<Order>() {
            Filter = x => x.Id == orderId && !x.IsComplete,
            UpdateExpression = SetPropertyCalls => SetPropertyCalls
                .SetProperty(o => o.IsComplete, true)
                .SetProperty(o => o.TotalAmount, isDiscount ? totalAmount : order.TotalAmount)
        }, cancellationToken);
        return new ApiResponse()
        {
            Success = true,
            StatusCode = (int)HttpStatusCode.OK,
            Message = "Order paid"
        };
    }
    #endregion

}
