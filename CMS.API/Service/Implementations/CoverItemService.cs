using CMS.Common.Exceptions;
using CMS.Repository.Criteria;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.service.DTOs.CoverItem;
using CMS.Service.DTOs.CoverItem;
using CMS.Service.Interfaces;
using CMS.Service.Record;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;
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
            Filter = x => x.Name.Trim().ToLower().Contains(request.Name!.Trim().ToLower()),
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
