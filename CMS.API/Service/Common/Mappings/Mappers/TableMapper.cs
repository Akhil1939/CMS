using CMS.Repository.Entities;
using CMS.Service.DTOs.Table;
using Riok.Mapperly.Abstractions;

namespace Service.Common.Mappings;
public partial class MapperlyMapper
{
    [MapProperty(nameof(Table.Id), nameof(TableDTO.TableId))]
    [MapProperty(nameof(Table.TableName), nameof(TableDTO.TableName))]
    [MapProperty(nameof(Table.TableCapacity), nameof(TableDTO.TableCapacity))]
    [MapProperty(nameof(Table.IsAvailable), nameof(TableDTO.IsAvailable))]
    [MapProperty(nameof(Table.RestaurantId), nameof(TableDTO.RestaurantId))]
    [MapProperty(nameof(Table.TableImagePath), nameof(TableDTO.TableImageUrl))]
    public static partial TableDTO MapTableToTableDTO(Table table);

    public static partial IEnumerable<TableDTO> MapTableToTableDTO(IEnumerable<Table> tables);

    [MapProperty(nameof(TableDTO.TableId), nameof(Table.Id))]
    [MapProperty(nameof(TableDTO.TableName), nameof(Table.TableName))]
    [MapProperty(nameof(TableDTO.TableCapacity), nameof(Table.TableCapacity))]
    [MapProperty(nameof(TableDTO.IsAvailable), nameof(Table.IsAvailable))]
    public static partial Table MapTableDTOToTable(TableDTO dto);
}
