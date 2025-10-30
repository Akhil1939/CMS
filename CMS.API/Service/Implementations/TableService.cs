using System.Data;
using System.Linq.Expressions;
using System.Net;
using CMS.Common.Models;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Table;
using CMS.Service.Interfaces;
using Service.Common.Mappings;
using static CMS.Common.Constants.Constant;

namespace CMS.Service.Implementations;

public class TableService(ITableRepository tableRepository): GenericService<Table, TableDTO>(tableRepository), ITableService 
{
    #region GetTableAsync
    public async Task<ApiResponse> GetTableAsync(int restaurantId, TableSearchDTO dto, CancellationToken cancellationToken)
    {
        Filters<Table> filters = new() 
        {
            Filter = x => x.RestaurantId == restaurantId 
                          && !x.IsDeleted
                          && (string.IsNullOrEmpty(dto.TableName) || x.TableName.ToLower().Contains(dto.TableName.ToLower())),
            IsPageRequest = true,
            PageNumber = dto.PageNumber,
            PageSize = dto.PageSize,
            Select = x => new(){
                Id = x.Id,
                RestaurantId = x.RestaurantId,
                TableName = x.TableName,
                TableCapacity = x.TableCapacity,
                IsAvailable = x.IsAvailable,
                TableImagePath = GenerateImageUrl(x.TableImagePath),
            }
        };

        if (!string.IsNullOrEmpty(dto.OrderBy))
        {
            if (dto.OrderBy.Equals("default"))
            {
                filters.OrderBy = [x => x.Id];
            }
            else
            {
                Expression<Func<Table, object>> orderByExpression = GetOrderByExpression(dto.OrderBy);
                if(orderByExpression != null)
                {
                    if (dto.SortDirection?.ToLower() == "desc")
                        filters.OrderByDescending = [orderByExpression];
                    else
                        filters.OrderBy = [orderByExpression];
                }
            }
        }

        (long count, IEnumerable<Table> tables) = await GetAllAsyncWithCount(filters , cancellationToken);

        IEnumerable<TableDTO> tableList = MapperlyMapper.Map<Table, TableDTO>(tables);

        return new ApiResponse(){
            Success = true,
            Message = "Table data fetched successfully",
            StatusCode = (int)HttpStatusCode.OK,
            Data = new { tables = tableList, count }
        };
    }
    #endregion

    #region GetOrderByExpression
    private static Expression<Func<Table, object>> GetOrderByExpression(string orderBy)
    {
        return orderBy.ToLower() switch
        {
            "tablename" => x => x.TableName,
            "tablecapacity" => x => x.TableCapacity,
            _ => x => x.Id
        };
    }        
    #endregion

    #region GenerateImageUrl
    private static string GenerateImageUrl(string? imageFileName)
    {
        if (string.IsNullOrEmpty(imageFileName))
            return $"/TableImages/default-table.jfif";

        return $"/TableImages/{imageFileName}";
    }        
    #endregion

    #region AddTableAsync
    public async Task<ApiResponse> AddTableAsync(TableDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.RestaurantId == dto.RestaurantId && !x.IsDeleted && x.TableName.ToLower().Equals(dto.TableName.ToLower()), cancellationToken);
        if(check){
            throw new DuplicateNameException(ErrorMessages.TableNameAlreadyExists);
        }
        Table table = MapperlyMapper.Map<TableDTO, Table>(dto);

        if (dto.ImgUrl != null && dto.ImgUrl.Length > 0)
        {
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "TableImages");
            if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);
            string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(dto.ImgUrl.FileName)}";
            string filePath = Path.Combine(uploadFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.ImgUrl.CopyToAsync(stream, cancellationToken);
            }
            table.TableImagePath = fileName;
        }
        table.CreatedDate = DateTime.UtcNow;
        await AddAsync(table, false, cancellationToken);
        return new ApiResponse(){
            Success = true,
            Message = SuccessMessages.TableAddedSuccessfully,
            StatusCode = (int)HttpStatusCode.OK
        };
    }
    #endregion

    #region EditTableAsync
    public async Task<ApiResponse> EditTableAsync(TableDTO dto, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(
            x => !x.IsDeleted && x.Id != dto.TableId && x.RestaurantId == dto.RestaurantId && x.TableName.ToLower().Equals(dto.TableName.ToLower()), cancellationToken
        );
        if(check) {
            throw new DuplicateNameException(ErrorMessages.TableNameAlreadyExists);
        }
        Table t = await GetFirstOrDefaultAsync(dto.TableId, cancellationToken) ?? throw new NullReferenceException(ErrorMessages.TableIdNotExists);

        string fileName = "";
        if (dto.ImgUrl != null && dto.ImgUrl.Length > 0)
        {
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "TableImages");
            if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);
            fileName = $"{Guid.NewGuid()}_{Path.GetFileName(dto.ImgUrl.FileName)}";
            string filePath = Path.Combine(uploadFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.ImgUrl.CopyToAsync(stream, cancellationToken);
            }
        }
        await UpdateAsync(new Filters<Table>() {
            Filter = x => x.Id == dto.TableId,
            UpdateExpression = SetPropertyCalls => SetPropertyCalls
                .SetProperty(t => t.RestaurantId, dto.RestaurantId)
                .SetProperty(t => t.TableName, dto.TableName)
                .SetProperty(t => t.TableCapacity, dto.TableCapacity)
                .SetProperty(t => t.IsAvailable, dto.IsAvailable)
                .SetProperty(t => t.TableImagePath, dto.ImgUrl != null && dto.ImgUrl.Length > 0 ? fileName : t.TableImagePath)
        }, cancellationToken);
        return new ApiResponse(){
            Success = true,
            Message = SuccessMessages.TableEditedSuccessfully,
            StatusCode = (int)HttpStatusCode.OK
        };
    }        
    #endregion

    #region DeleteTableAsync
    public async Task<ApiResponse> DeleteTableAsync(int tableId, CancellationToken cancellationToken)
    {
        bool check = await AnyAsync(x => x.Id == tableId && !x.IsDeleted && x.IsAvailable, cancellationToken);
        if(!check)
        {
            throw new NullReferenceException(ErrorMessages.TableIdNotExists);
        }
        await RemoveAsync(tableId, cancellationToken);
        return new ApiResponse(){
            Success = true,
            Message = SuccessMessages.TableDeletedSuccessfully,
            StatusCode = (int)HttpStatusCode.OK
        };
    }        
    #endregion

    #region GetAllTableAsync
    public async Task<ApiResponse> GetAllTableAsync(int restaurantId, CancellationToken cancellationToken)
    {
        Filters<Table> filters = new() 
        {
            Filter = x => x.RestaurantId == restaurantId && !x.IsDeleted,
            Select = x => new(){
                Id = x.Id,
                RestaurantId = x.RestaurantId,
                TableName = x.TableName,
                TableCapacity = x.TableCapacity,
                IsAvailable = x.IsAvailable,
                TableImagePath = GenerateImageUrl(x.TableImagePath),
            }
        };
        (long count, IEnumerable<Table> tables) = await GetAllAsyncWithCount(filters , cancellationToken);

        IEnumerable<TableDTO> tableList = MapperlyMapper.Map<Table, TableDTO>(tables);

        return new ApiResponse(){
            Success = true,
            Message = "Table data fetched successfully",
            StatusCode = (int)HttpStatusCode.OK,
            Data = new { tables = tableList, count }
        };
    }        
    #endregion

    #region CheckTableIsAvailable
    public async Task<bool> CheckTableIsAvailable(int restaurantId, int tableId, CancellationToken cancellationToken)
    {
        return await AnyAsync(x => x.Id == tableId && x.RestaurantId == restaurantId && x.IsAvailable && !x.IsDeleted, cancellationToken);
    }   
    #endregion

    #region UpdateTableAvailability
    public async Task UpdateTableAvailability(int tableId, CancellationToken cancellationToken)
    {
        Table? table = await GetFirstOrDefaultAsync(tableId, cancellationToken);
        if (table != null)
        {
            await UpdateAsync(new Filters<Table>() {
                Filter = x => x.Id == tableId,
                UpdateExpression = SetPropertyCalls => SetPropertyCalls
                    .SetProperty(t => t.IsAvailable, false)
                    .SetProperty(t => t.ModifiedDate, DateTime.UtcNow)
            }, cancellationToken);
        }
    }    
    #endregion
}
