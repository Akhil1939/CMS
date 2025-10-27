using CMS.Common.Models;
using CMS.Service.DTOs.Rating;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;

public class RatingController(IRatingService ratingService): BaseController
{
    #region AddRating
    [HttpPost]
    public async Task<IActionResult> AddRating([FromBody] RatingDTO dto, CancellationToken cancellationToken)
    {
        ApiResponse response = await ratingService.AddRatingAsync(dto, cancellationToken);
        return ResponseHandler(response);
    }   
    #endregion
}
