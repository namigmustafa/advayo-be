using Microsoft.AspNetCore.Mvc;
using YouforceTalent.API.Utils;
using YouforceTalent.Application.Utils;

namespace YouforceTalent.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BaseController : ControllerBase
{
    protected new IActionResult Ok()
    {
        return base.Ok(Envelope.Ok());
    }

    protected IActionResult Ok<T>(T result)
    {
        return base.Ok(Envelope.Ok(result));
    }

    protected IActionResult BadRequest(string errorMessage)
    {
        return base.BadRequest(Envelope.Error(errorMessage));
    }

    protected IActionResult NotFound(string errorMessage)
    {
        return base.NotFound(Envelope.Error(errorMessage));
    }

    protected IActionResult FromResult(Result result)
    {
        if(!result.IsSuccess)
        {
            switch (result.Error.Code)
            {
                case Errors.NOT_FOUND_ERROR:
                    return NotFound(result.Error.Message);
                case Errors.VALIDATION_ERROR:
                    return BadRequest(result.Error.Message);
            }
        }

        return Ok(result.Data);
    }
}
