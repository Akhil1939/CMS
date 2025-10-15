using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Dashboard;

namespace CMS.Service.Interfaces;

public interface IDashboardService: IGenericService<Menu, DashboardDTO>
{
    Task<ApiResponse> GetDashboardData(int restaurantId, CancellationToken cancellationToken);
}
