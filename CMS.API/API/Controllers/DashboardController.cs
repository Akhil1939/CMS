using CMS.API.AuthenticationAttribute;
using CMS.Common.Models;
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
        ApiResponse response = await dashboardService.GetDashboardData(restaurantId, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion
}
