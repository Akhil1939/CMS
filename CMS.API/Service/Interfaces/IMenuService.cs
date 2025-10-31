using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Menu;

namespace CMS.Service.Interfaces;

public interface IMenuService: IGenericService<Menu, MenuItemListDTO>
{
    Task<IEnumerable<MenuItemListDTO>> GetMenuAsync(string token, CancellationToken cancellationToken);
    Task AddMenuAsync(MenuItemListDTO dto, CancellationToken cancellationToken);
    Task EditMenuAsync(MenuItemListDTO dto, CancellationToken cancellationToken);
    Task DeleteMenuAsync(int menuId, CancellationToken cancellationToken);
    Task<IEnumerable<MenuDTO>> GetAllMenuAsync(string token, CancellationToken cancellationToken);
    Task<bool> ChangeMenuActive(int menuId, CancellationToken cancellationToken);
}
