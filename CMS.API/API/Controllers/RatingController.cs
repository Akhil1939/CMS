using System.Net;
using CMS.Common.Models;
using CMS.Service.DTOs.Rating;
using CMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static CMS.Common.Constants.Constant;

namespace CMS.API.Controllers;

public class RatingController(IRatingService ratingService): BaseController
{
    #region AddRating
    [HttpPost]
    public async Task<IActionResult> AddRating([FromBody] RatingDTO dto, CancellationToken cancellationToken)
    {
        await ratingService.AddRatingAsync(dto, cancellationToken);
        return ResponseHandler(new ApiResponse { Success = true, Message = SuccessMessages.RattingAddedSuccessfully, StatusCode = (int)HttpStatusCode.OK });
    }   
    #endregion
}
