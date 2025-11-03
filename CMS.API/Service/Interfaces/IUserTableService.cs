using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Dashboard;
using CMS.Service.DTOs.UserTable;

namespace CMS.Service.Interfaces;

public interface IUserTableService: IGenericService<BookedTable, BookTableDTO>
{
    Task BookTableAsync(BookTableDTO dto, CancellationToken cancellationToken);
    Task<IEnumerable<TimeSlot>> GetAvailableSlotsAsync(int restaurantId, int tableId, DateOnly bookingDate, CancellationToken cancellationToken);
    Task<List<BookedTableData>> GetTodaysBooking(int restaurantId, CancellationToken cancellationToken);
    Task DeleteBookedTableByTableId(int tableId, CancellationToken cancellationToken);
}
