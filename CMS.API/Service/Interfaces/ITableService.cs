using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Table;

namespace CMS.Service.Interfaces;

public interface ITableService: IGenericService<Table, TableDTO>
{
    Task<ApiResponse> GetTableAsync(int restaurantId, TableSearchDTO dto, CancellationToken cancellationToken);
    Task<ApiResponse> AddTableAsync(TableDTO dto, CancellationToken cancellationToken);
    Task<ApiResponse> EditTableAsync(TableDTO dto, CancellationToken cancellationToken);
    Task<ApiResponse> DeleteTableAsync(int tableId, CancellationToken cancellationToken);
    Task<ApiResponse> GetAllTableAsync(int restaurantId, CancellationToken cancellationToken);
    Task<bool> CheckTableIsAvailable(int restaurantId, int tableId, CancellationToken cancellationToken);
    Task UpdateTableAvailability(int tableId, CancellationToken cancellationToken);
}
 