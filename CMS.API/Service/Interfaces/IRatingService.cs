using CMS.Common.Models;
using CMS.Repository.Entities;
using CMS.Service.DTOs.Rating;

namespace CMS.Service.Interfaces;

public interface IRatingService: IGenericService<Rating, RatingDTO>
{
    Task AddRatingAsync(RatingDTO dto, CancellationToken cancellationToken);
}
