using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Dashboard;
using CMS.Service.Interfaces;

namespace CMS.Service.Implementations;

public class DahboardService(IDashboardRepository repository, IMenuItemService menuItemService, IUserTableService userTableService): GenericService<Menu, DashboardDTO>(repository), IDashboardService
{
    #region GetDashboardData
    public async Task<ApiResponse> GetDashboardData(int restaurantId, CancellationToken cancellationToken)
    {
        DashboardDTO dashboardData = new (){
            TotalMenuItem = await menuItemService.GetTotalMenuItem(restaurantId, cancellationToken),
            AvailableMenuItems = await menuItemService.GetAvailableMenuItem(restaurantId, cancellationToken),
            TopRatedMenuItems = await menuItemService.GetTopRatedMenuItems(restaurantId, 5, cancellationToken),
            BookedTableDatas = await userTableService.GetTodaysBooking(restaurantId, cancellationToken)
        };

        return new ApiResponse() {
            Success = true,
            Message = "Dashboard data fetched successfully",
            StatusCode = 200,
            Data = dashboardData
        };
    }   
    #endregion
}
