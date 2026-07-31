using System.Security.Claims;
using LoanManagement.API.Common;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.API.Controllers
{
    /// <summary>
    /// Base controller providing translation of ServiceResult -> IActionResult.
    /// Keeps HTTP concerns (status codes) here, out of the service layer.
    /// </summary>
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        /// <summary>Extracts the authenticated user's Id from the JWT NameIdentifier claim.</summary>
        protected int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        protected IActionResult FromResult(ServiceResult result)
        {
            if (result.Success)
                return Ok(new { message = result.Message });

            return result.ResultType switch
            {
                ServiceResultType.NotFound => NotFound(new { message = result.Message }),
                ServiceResultType.Unauthorized => Unauthorized(new { message = result.Message }),
                ServiceResultType.Conflict => Conflict(new { message = result.Message }),
                _ => BadRequest(new { message = result.Message })
            };
        }

        protected IActionResult FromResult<T>(ServiceResult<T> result)
        {
            if (result.Success)
            {
                return result.ResultType == ServiceResultType.Created
                    ? Ok(result.Data)   // simple API, keep 200 with payload rather than 201+Location
                    : Ok(result.Data);
            }

            return result.ResultType switch
            {
                ServiceResultType.NotFound => NotFound(new { message = result.Message }),
                ServiceResultType.Unauthorized => Unauthorized(new { message = result.Message }),
                ServiceResultType.Conflict => Conflict(new { message = result.Message }),
                _ => BadRequest(new { message = result.Message })
            };
        }
    }
}
