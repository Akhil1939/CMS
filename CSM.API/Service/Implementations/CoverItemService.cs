using CSM.Common.Exceptions;
using CSM.Repository.Criteria;
using CSM.Repository.Entities;
using CSM.Repository.Interfaces;
using CSM.service.DTOs.CoverItem;
using CSM.Service.DTOs.CoverItem;
using CSM.Service.Interfaces;
using CSM.Service.Record;
using Service.Common.Mappings;

namespace CSM.Service.Implementations;
public class CoverItemService(ICoverItemRepository repository) : GenericService<CoverItem, CoverItemDTO>(repository), ICoverItemService
{
    public async Task<CoverItemDTO> GetById(int id, CancellationToken cancellationToken)
    {
        CoverItem item = await GetFirstOrDefaultAsync(id, cancellationToken) ?? throw new ResourceNotFoundException(nameof(CoverItem));
        return MapperlyMapper.Map<CoverItem, CoverItemDTO>(item);
    }

    public async Task<PageResponseRecord<CoverItemDTO>> Search(CoverItemSearchDTO request, CancellationToken cancellationToken)
    {
        (long count, IEnumerable<CoverItem> data) = await GetAllAsyncWithCount(new Filters<CoverItem>()
        {
            Filter = x => x.Name.Trim().ToLower().Contains(request.Name.Trim().ToLower()),
            Select = x => new()
            {
                Id = x.Id,
                Name = x.Name,
                Url = x.Url,
            }

        }, cancellationToken);

        return new(count, MapperlyMapper.Map<CoverItem, CoverItemDTO>(data));

    }

    public async Task Post(CoverItemDTO item, CancellationToken cancellationToken)
    {
        CoverItem coverItem = MapperlyMapper.Map<CoverItemDTO, CoverItem>(item);
        await AddAsync(item, false, cancellationToken);
        return;
    }

    public async Task Update(CoverItemDTO item, CancellationToken cancellationToken)
    {
        CoverItem coverItem = await GetFirstOrDefaultAsync(item.Id, cancellationToken) ?? throw new ResourceNotFoundException(nameof(CoverItem));

        coverItem = MapperlyMapper.Map<CoverItemDTO, CoverItem>(item);

        await UpdateAsync(coverItem, false, cancellationToken);

        return;

    }

    public async Task Delete(int id, CancellationToken cancellationToken)
    {
        await RemoveAsync(id, cancellationToken);
        return;
    }
}
