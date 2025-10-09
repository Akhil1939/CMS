using CMS.API.FilterAttributes;
using CMS.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;
[Route("api/[controller]")]
[ApiController]
[ModelStateValidator]

public class BaseController : ControllerBase
{
    protected IActionResult ResponseHandler(ApiResponse response)
    {
        return StatusCode(response.StatusCode, response);
    }
}