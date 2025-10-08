using CSM.Repository.DTOs.Common;

namespace CSM.service.DTOs.CoverItem;
public class CoverItemSearchDTO : PageRequestDTO
{
    public string Name { get; set; }
}
