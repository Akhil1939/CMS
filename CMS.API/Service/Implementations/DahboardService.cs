using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Dashboard;
using CMS.Service.Interfaces;

namespace CMS.Service.Implementations;

public class DahboardService(IDashboardRepository repository, IMenuItemService menuItemService, IUserTableService userTableService, IOrderService orderService): GenericService<Menu, DashboardDTO>(repository), IDashboardService
{
    #region GetDashboardData
    public async Task<DashboardDTO> GetDashboardData(int restaurantId, CancellationToken cancellationToken)
    {
        return new (){
            TotalMenuItem = await menuItemService.GetTotalMenuItem(restaurantId, cancellationToken),
            AvailableMenuItems = await menuItemService.GetAvailableMenuItem(restaurantId, cancellationToken),
            TopRatedMenuItems = await menuItemService.GetTopRatedMenuItems(restaurantId, 5, cancellationToken),
            BookedTableDatas = await userTableService.GetTodaysBooking(restaurantId, cancellationToken),
            TotalOrder = await orderService.GetTotalOrder(cancellationToken),
            TotalRevenue = await orderService.GetTotalRevenue(cancellationToken)
        };
    }   
    #endregion
}
