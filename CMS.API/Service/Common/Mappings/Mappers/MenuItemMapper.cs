using CMS.Repository.Entities;
using CMS.Service.DTOs.Menu;
using Riok.Mapperly.Abstractions;

namespace Service.Common.Mappings;

public partial class MapperlyMapper
{
    [MapProperty(nameof(MenuItemDTO.MenuItemId), nameof(MenuItem.Id))]
    [MapProperty(nameof(MenuItemDTO.MenuId), nameof(MenuItem.MenuId))]
    [MapProperty(nameof(MenuItemDTO.MenuName), nameof(MenuItem.Name))]
    [MapProperty(nameof(MenuItemDTO.MenuDesc), nameof(MenuItem.Description))]
    [MapProperty(nameof(MenuItemDTO.Price), nameof(MenuItem.Price))]
    public static partial MenuItem MapMenuItemDTOToMenuItem(MenuItemDTO dto);

    [MapProperty(nameof(MenuItem.Id), nameof(MenuItemExcelDTO.MenuItemId))]
    [MapProperty(nameof(MenuItem.Menu.Title), nameof(MenuItemExcelDTO.MenuName))]
    [MapProperty(nameof(MenuItem.Name), nameof(MenuItemExcelDTO.MenuItemName))]
    [MapProperty(nameof(MenuItem.Description), nameof(MenuItemExcelDTO.MenuItemDesc))]
    [MapProperty(nameof(MenuItem.Price), nameof(MenuItemExcelDTO.Price))]
    public static partial MenuItemExcelDTO MapMenuItemToMenuItemExcelDTO(MenuItem menuItem);
    public static partial IEnumerable<MenuItemExcelDTO> MapMenuItemToMenuItemExcelDTO(IEnumerable<MenuItem> menuItem);
}
