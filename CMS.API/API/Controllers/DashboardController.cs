using CMS.API.AuthenticationAttribute;
using CMS.Common.Models;
using CMS.Service.DTOs.Dashboard;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class DashboardController(IDashboardService dashboardService): BaseController
{
    #region GetDashboardData
    [CustomAuthentication]
    [HttpGet]
    public async Task<IActionResult> GetDashboardData(int restaurantId, CancellationToken cancellationToken)
    {
        DashboardDTO dashboardData = await dashboardService.GetDashboardData(restaurantId, cancellationToken);
        return ResponseHandler(new ApiResponse() { Success = true, Message = "Dashboard data fetched successfully", StatusCode = 200, Data = dashboardData });
    }   
    #endregion
}
