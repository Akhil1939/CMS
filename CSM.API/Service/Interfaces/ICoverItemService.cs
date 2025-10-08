using CSM.Repository.Entities;
using CSM.service.DTOs.CoverItem;
using CSM.Service.DTOs.CoverItem;
using CSM.Service.Record;

namespace CSM.Service.Interfaces;
public interface ICoverItemService : IGenericService<CoverItem, CoverItemDTO>
{
    Task<CoverItemDTO> GetById(int id, CancellationToken cancellationToken);

    Task<PageResponseRecord<CoverItemDTO>> Search(CoverItemSearchDTO request, CancellationToken cancellationToken);

    Task Post(CoverItemDTO item, CancellationToken cancellationToken);

    Task Update(CoverItemDTO item, CancellationToken cancellationToken);

    Task Delete(int id, CancellationToken cancellationToken);
}