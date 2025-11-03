using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Rating;
using CMS.Service.Interfaces;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;

public class RatingService(IRatingRepository repository) : GenericService<Rating, RatingDTO>(repository), IRatingService
{
    #region AddRatingAsync
    public async Task AddRatingAsync(RatingDTO dto, CancellationToken cancellationToken)
    {
        Rating rating = MapperlyMapper.Map<RatingDTO, Rating>(dto);
        rating.CreatedDate = DateTime.UtcNow;
        await AddAsync(rating, false, cancellationToken);
    }   
    #endregion
}
