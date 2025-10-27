using CMS.Repository.Entities;
using CMS.service.DTOs.CoverItem;
using CMS.Service.DTOs.CoverItem;
using CMS.Service.Record;

namespace CMS.Service.Interfaces;
public interface ICoverItemService : IGenericService<CoverItem, CoverItemDTO>
{
    Task<CoverItemDTO> GetById(int id, CancellationToken cancellationToken);

    Task<PageResponseRecord<CoverItemDTO>> Search(CoverItemSearchDTO request, CancellationToken cancellationToken);

    Task Post(CoverItemDTO item, CancellationToken cancellationToken);

    Task Update(CoverItemDTO item, CancellationToken cancellationToken);

    Task Delete(int id, CancellationToken cancellationToken);
}