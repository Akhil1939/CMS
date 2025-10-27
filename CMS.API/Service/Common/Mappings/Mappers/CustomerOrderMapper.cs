using CMS.Repository.Entities;
using CMS.Service.DTOs.CustomerOrder;
using CMS.Service.DTOs.Order;
using Riok.Mapperly.Abstractions;

namespace Service.Common.Mappings;

public partial class MapperlyMapper
{
    [MapProperty(nameof(CustomerOrderDTO.CustomerOrderId), nameof(CustomerOrder.Id))]
    [MapProperty(nameof(CustomerOrderDTO.CustomerName), nameof(CustomerOrder.CustomerName))]
    [MapProperty(nameof(CustomerOrderDTO.CustomerPhoneNo), nameof(CustomerOrder.CustomerPhoneNo))]
    [MapProperty(nameof(CustomerOrderDTO.CustomerEmail), nameof(CustomerOrder.CustomerEmail))]
    [MapProperty(nameof(CustomerOrderDTO.OTP), nameof(CustomerOrder.OTP))]
    public static partial CustomerOrder MapCustomerOrderDTOToCustomerOrder(CustomerOrderDTO dto);
}
