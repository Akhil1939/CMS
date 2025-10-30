using CMS.Repository.Entities;
using CMS.Service.DTOs.Rating;
using Riok.Mapperly.Abstractions;

namespace Service.Common.Mappings;

public partial class MapperlyMapper
{
    [MapProperty(nameof(RatingDTO.MenuItemId), nameof(Rating.MenuItemId))]
    [MapProperty(nameof(RatingDTO.CustomerName), nameof(Rating.CustomerName))]
    [MapProperty(nameof(RatingDTO.CustomerEmail), nameof(Rating.CustomerEmail))]
    [MapProperty(nameof(RatingDTO.Comment), nameof(Rating.Comment))]
    [MapProperty(nameof(RatingDTO.Score), nameof(Rating.Score))]
    public static partial Rating MapRatingDTOToRating(RatingDTO dto);
}
