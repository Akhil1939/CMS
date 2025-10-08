using CSM.API.FilterAttributes;
using Microsoft.AspNetCore.Mvc;

namespace CSM.API.Controllers;
[Route("api/[controller]")]
[ApiController]
[ModelStateValidator]

public class BaseController : ControllerBase
{

}