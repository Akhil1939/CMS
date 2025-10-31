using System.Linq.Expressions;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Dashboard;
using CMS.Service.DTOs.UserTable;
using CMS.Service.Interfaces;
using Service.Common.Mappings;
using static CMS.Common.Constants.Constant;

namespace CMS.Service.Implementations;

public class UserTableService(IBookedTableRepository repository, ITableService tableService): GenericService<BookedTable, BookTableDTO>(repository), IUserTableService
{
    public async Task BookTableAsync(BookTableDTO dto, CancellationToken cancellationToken)
    {
        bool check = await tableService.CheckTableIsAvailable(dto.RestaurantId, dto.TableId, cancellationToken);
        if (!check)
        {
            throw new NullReferenceException(ErrorMessages.TableNotAvailable);
        }
        BookedTable bookedTable = MapperlyMapper.Map<BookTableDTO, BookedTable>(dto);
        bookedTable.BookingDate = dto.Bookingdate;
        await AddAsync(bookedTable, false, cancellationToken);
        // await tableService.UpdateTableAvailability(dto.TableId, cancellationToken);
    }

    public async Task<IEnumerable<TimeSlot>> GetAvailableSlotsAsync(int restaurantId, int tableId, DateOnly bookingDate, CancellationToken cancellationToken)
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

        return bookedTables.Select(bt => new TimeSlot
        {
            StartTime = bt.StartTime,
            EndTime = bt.EndTime
        });
    }

    public async Task<List<BookedTableData>> GetTodaysBooking(int restaurantId, CancellationToken cancellationToken)
    {
        DateOnly currentDate = DateOnly.FromDateTime(DateTime.Now);
        IEnumerable<BookedTable> bookedTables = await GetAllAsync(new Filters<BookedTable>{
            Filter = x => x.Table.RestaurantId == restaurantId && x.BookingDate == currentDate,
            Select = x => new BookedTable
            {
                CustomerPhoneNo = x.CustomerPhoneNo,
                CustomerName = x.CustomerName,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                Table = new Table() {
                    TableName = x.Table.TableName
                }
            },
            OrderBy = [ x => x.StartTime, x => x.EndTime ]
        }, cancellationToken);
        IEnumerable<BookedTableData> bookedTableList = MapperlyMapper.Map<BookedTable, BookedTableData>(bookedTables);
        return bookedTableList.ToList();
    }

    public async Task DeleteBookedTableByTableId(int tableId, CancellationToken cancellationToken)
    {
        await RemoveRangeAsync(new Filters<BookedTable>() {
            Filter = x => x.TableId == tableId
        }, cancellationToken);
    }
    
}
