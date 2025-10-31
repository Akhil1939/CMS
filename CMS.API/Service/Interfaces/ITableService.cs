using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Table;

namespace CMS.Service.Interfaces;

public interface ITableService: IGenericService<Table, TableDTO>
{
    Task<(IEnumerable<TableDTO> tableList, long count)> GetTableAsync(int restaurantId, TableSearchDTO dto, CancellationToken cancellationToken);
    Task AddTableAsync(TableDTO dto, CancellationToken cancellationToken);
    Task EditTableAsync(TableDTO dto, CancellationToken cancellationToken);
    Task DeleteTableAsync(int tableId, CancellationToken cancellationToken);
    Task<(IEnumerable<TableDTO> tableList, long count)> GetAllTableAsync(int restaurantId, CancellationToken cancellationToken);
    Task<bool> CheckTableIsAvailable(int restaurantId, int tableId, CancellationToken cancellationToken);
    Task UpdateTableAvailability(int tableId, CancellationToken cancellationToken);
}
 