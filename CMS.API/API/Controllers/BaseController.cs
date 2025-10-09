using CMS.API.FilterAttributes;
using Microsoft.AspNetCore.Mvc;

namespace CMS.API.Controllers;
[Route("api/[controller]")]
[ApiController]
[ModelStateValidator]

public class BaseController : ControllerBase
{

}