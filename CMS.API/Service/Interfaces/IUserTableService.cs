using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Table;
using CMS.Service.DTOs.UserTable;

namespace CMS.Service.Interfaces;

public interface IUserTableService: IGenericService<BookedTable, BookTableDTO>
{
    Task<ApiResponse> BookTableAsync(BookTableDTO dto, CancellationToken cancellationToken);
    Task<ApiResponse> GetAvailableSlotsAsync(int restaurantId, int tableId, DateOnly bookingDate, CancellationToken cancellationToken);
}
