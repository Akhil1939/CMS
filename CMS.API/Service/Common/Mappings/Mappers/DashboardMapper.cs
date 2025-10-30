using CMS.Repository.Entities;
using CMS.Service.DTOs.Dashboard;
using Riok.Mapperly.Abstractions;

namespace Service.Common.Mappings;
public static partial class MapperlyMapper
{
    [MapProperty(nameof(BookedTable.StartTime), nameof(BookedTableData.StartTime))]
    [MapProperty(nameof(BookedTable.EndTime), nameof(BookedTableData.EndTime))]
    [MapProperty(nameof(BookedTable.CustomerName), nameof(BookedTableData.CustomerName))]
    [MapProperty(nameof(BookedTable.CustomerPhoneNo), nameof(BookedTableData.PhoneNo))]
    [MapProperty(nameof(BookedTable.Table.TableName), nameof(BookedTableData.TableName))]
    public static partial BookedTableData MapBookedTableToBookedTableDTO(BookedTable bookedTable);
    public static partial IEnumerable<BookedTableData> MapBookedTableToBookedTableDTO(IEnumerable<BookedTable> bookedTable);
}
