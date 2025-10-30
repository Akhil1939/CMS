using System.Linq.Expressions;
using System.Net;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Table;
using CMS.Service.DTOs.UserTable;
using CMS.Service.Interfaces;
using Npgsql.EntityFrameworkCore.PostgreSQL.Query.Expressions.Internal;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;

public class UserTableService(IBookedTableRepository repository, ITableService tableService): GenericService<BookedTable, BookTableDTO>(repository), IUserTableService
{
    public async Task<ApiResponse> BookTableAsync(BookTableDTO dto, CancellationToken cancellationToken)
    {
        bool check = await tableService.CheckTableIsAvailable(dto.RestaurantId, dto.TableId, cancellationToken);
        if (!check)
        {
            return new ApiResponse(){
                Success = false,
                Message = "Table is not available",
                StatusCode = (int)HttpStatusCode.BadRequest
            };
        }
        BookedTable bookedTable = MapperlyMapper.Map<BookTableDTO, BookedTable>(dto);
        bookedTable.BookingDate = dto.Bookingdate;
        await AddAsync(bookedTable, false, cancellationToken);
        // await tableService.UpdateTableAvailability(dto.TableId, cancellationToken);
         return new ApiResponse(){
            Success = true,
            Message = "Table added succesfully",
            StatusCode = (int)HttpStatusCode.OK
        };
    }

    public async Task<ApiResponse> GetAvailableSlotsAsync(int restaurantId, int tableId, DateOnly bookingDate, CancellationToken cancellationToken)
    {
        DateOnly currentDate = DateOnly.FromDateTime(DateTime.Now);
        var currentTime = TimeOnly.FromDateTime(DateTime.Now);
        Expression<Func<BookedTable, bool>> filter = x => x.Table.RestaurantId == restaurantId && 
                                        x.TableId == tableId && 
                                        x.BookingDate == bookingDate;

        if (bookingDate == currentDate)
        {
            filter = x => x.Table.RestaurantId == restaurantId && 
                        x.TableId == tableId && 
                        x.BookingDate == bookingDate &&
                        x.EndTime > currentTime;
        }

        IEnumerable<BookedTable> bookedTables = await GetAllAsync(new Filters<BookedTable>{
            Filter = filter,
            Select = x => new BookedTable
            {
                StartTime = x.StartTime,
                EndTime = x.EndTime
            },
            OrderBy = [x => x.StartTime]
        }, cancellationToken);

        IEnumerable<TimeSlot> bookedSlots = bookedTables.Select(bt => new TimeSlot
        {
            StartTime = bt.StartTime,
            EndTime = bt.EndTime
        });

        return new ApiResponse()
        {
            Success = true,
            Message = "Available slots fetched successfully",
            Data = bookedSlots,
            StatusCode = (int)HttpStatusCode.OK
        };
    }
    
}
