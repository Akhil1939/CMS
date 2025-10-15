using CMS.Repository.DTOs.Common;

namespace CMS.Service.DTOs.Table;

public class TableSearchDTO: PageRequestDTO
{
    public string TableName { get; set; } = string.Empty;
}
