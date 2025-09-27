using Microsoft.AspNetCore.Mvc;

namespace Pack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BaseController : ControllerBase
{
    //protected ActionResult<T> OkOrNotFound<T>(T value) => value is null ? NotFound() : Ok(value);
    
    protected IActionResult OkOrNotFound(object? result)
    {
        return result is null ? NotFound() : Ok(result);
    }
}