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
    [MapProperty(nameof(MenuItemDTO.MenuImgLink), nameof(MenuItem.ImageURL))]
    public static partial MenuItem MapMenuItemDTOToMenuItem(MenuItemDTO dto);
}
