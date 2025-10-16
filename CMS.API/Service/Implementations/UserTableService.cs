using System.Net;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Table;
using CMS.Service.DTOs.UserTable;
using CMS.Service.Interfaces;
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
        await AddAsync(bookedTable, false, cancellationToken);
        await tableService.UpdateTableAvailability(dto.TableId, cancellationToken);
         return new ApiResponse(){
            Success = true,
            Message = "Table added succesfully",
            StatusCode = (int)HttpStatusCode.OK
        };
    }
}
