using System.Net;
using System.Security.Cryptography.X509Certificates;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Table;
using CMS.Service.Interfaces;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;

public class TableService(ITableRepository tableRepository): GenericService<Table, TableDTO>(tableRepository), ITableService 
{
    public async Task<ApiResponse> GetTableAsync(int resturantId, TableSearchDTO dto, CancellationToken cancellationToken)
    {
        (long count, IEnumerable<Table> tables) = await GetAllAsyncWithCount(new Filters<Table>() {
            Filter = x => x.RestaurantId == resturantId && !x.IsDeleted,
            IsPageRequest = true,
            PageNumber = dto.PageNumber,
            PageSize = dto.PageSize
        }, cancellationToken);

        IEnumerable<TableDTO> tableList = MapperlyMapper.Map<Table, TableDTO>(tables);

        return new ApiResponse(){
            Success = true,
            Message = "Table data fetched successfully",
            StatusCode = (int)HttpStatusCode.OK,
            Data = new { tables = tableList, count }
        };
    }

    public async Task<ApiResponse> AddTableAsync(TableDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.RestaurantId == dto.RestaurantId && !x.IsDeleted && x.TableName.ToLower().Equals(dto.TableName.ToLower()), cancellationToken);
        if(check){
            return new ApiResponse(){
                Success = false,
                Message = "Table with the same name already exists",
                StatusCode = (int)HttpStatusCode.BadRequest
            };
        }

        Table table = MapperlyMapper.Map<TableDTO, Table>(dto);
        await AddAsync(table, false, cancellationToken);
        return new ApiResponse(){
            Success = true,
            Message = "Table added successfully",
            StatusCode = (int)HttpStatusCode.OK
        };
    }

    public async Task<ApiResponse> EditTableAsync(TableDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(
            x => !x.IsDeleted && x.Id != dto.TableId && x.RestaurantId == dto.RestaurantId && x.TableName.ToLower().Equals(dto.TableName.ToLower()), cancellationToken
        );
        if(check) {
            return new ApiResponse(){
                Success = false,
                Message = "Table with the same name already exists",
                StatusCode = (int)HttpStatusCode.BadRequest
            };
        }

        Table table = MapperlyMapper.Map<TableDTO, Table>(dto);
        await UpdateAsync(table, false, cancellationToken);
        return new ApiResponse(){
            Success = true,
            Message = "Table updated successfully",
            StatusCode = (int)HttpStatusCode.OK
        };
    }

    public async Task<ApiResponse> DeleteTableAsync(int tableId, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.Id == tableId && !x.IsDeleted && x.IsAvailable, cancellationToken);
        if(!check)
        {
            return new ApiResponse(){
                Success = false,
                Message = "Table with this id does'nt exists",
                StatusCode = (int)HttpStatusCode.BadRequest
            };
        }
        await RemoveAsync(tableId, cancellationToken);
        return new ApiResponse(){
            Success = true,
            Message = "Table deleted successfully",
            StatusCode = (int)HttpStatusCode.OK
        };
    }
    
}
