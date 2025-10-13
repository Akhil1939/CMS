using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Menu;

namespace CMS.Service.Interfaces;

public interface IMenuService: IGenericService<Menu, MenuItemListDTO>
{
    Task<ApiResponse> GetMenuAsync(string token, CancellationToken cancellationToken);
    Task<ApiResponse> AddMenuAsync(MenuItemListDTO dto, CancellationToken cancellationToken);
    Task<ApiResponse> EditMenuAsync(MenuItemListDTO dto, CancellationToken cancellationToken);
    Task<ApiResponse> DeleteMenuAsync(int menuId, CancellationToken cancellationToken);
    Task<ApiResponse> GetAllMenuAsync(string token, CancellationToken cancellationToken);
    Task<ApiResponse> ChangeMenuActive(int menuId, CancellationToken cancellationToken);
}
