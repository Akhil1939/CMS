using CMS.Repository.Entities;
using CMS.Service.DTOs.CoverItem;

namespace Service.Common.Mappings;
public partial class MapperlyMapper
{
    public static partial CoverItemDTO MapCoverItemToCoverItemDto(CoverItem item);
    public static partial CoverItem MapCoverDtoItemToCoverItem(CoverItemDTO item);
    public static partial IEnumerable<CoverItemDTO> MapCoverItemToCoverItemDto(IEnumerable<CoverItem> item);
    public static partial IEnumerable<CoverItem> MapCoverDtoItemToCoverItem(IEnumerable<CoverItemDTO> item);
}
