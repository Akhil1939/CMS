using System.Net;
using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Repository.Interfaces;
using CMS.Service.DTOs.Rating;
using CMS.Service.Interfaces;
using Service.Common.Mappings;

namespace CMS.Service.Implementations;

public class RatingService(IRatingRepository repository) : GenericService<Rating, RatingDTO>(repository), IRatingService
{
    #region AddRatingAsync
    public async Task<ApiResponse> AddRatingAsync(RatingDTO dto, CancellationToken cancellationToken)
    {
        Rating rating = MapperlyMapper.Map<RatingDTO, Rating>(dto);
        rating.CreatedDate = DateTime.UtcNow;
        await AddAsync(rating, false, cancellationToken);
        return new ApiResponse { Success = true, Message = "Ratting added successfully", StatusCode = (int)HttpStatusCode.OK };
    }   
    #endregion
}
