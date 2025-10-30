using CMS.Repository.Entities;
using CMS.Service.DTOs.Table;
using CMS.Service.DTOs.UserTable;
using Riok.Mapperly.Abstractions;
namespace Service.Common.Mappings;

public partial class MapperlyMapper
{
    [MapProperty(nameof(BookedTable.CustomerName), nameof(BookTableDTO.CustomerName))]
    [MapProperty(nameof(BookedTable.CustomerPhoneNo), nameof(BookTableDTO.CustomerPhoneNo))]
    [MapProperty(nameof(BookedTable.CustomerEmail), nameof(BookTableDTO.CustomerEmail))]
    [MapProperty(nameof(BookedTable.TableId), nameof(BookTableDTO.TableId))]
    [MapProperty(nameof(BookedTable.StartTime), nameof(BookTableDTO.StartTime))]
    [MapProperty(nameof(BookedTable.EndTime), nameof(BookTableDTO.EndTime))]
    public static partial BookedTable MapBookTableDTOToBookTable(BookTableDTO dto);
}
