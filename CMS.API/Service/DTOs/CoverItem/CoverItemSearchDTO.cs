using CMS.Repository.DTOs.Common;

namespace CMS.service.DTOs.CoverItem;
public class CoverItemSearchDTO : PageRequestDTO
{
    public string? Name { get; set; }
}
