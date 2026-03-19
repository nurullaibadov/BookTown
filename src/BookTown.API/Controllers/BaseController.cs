using BookTown.API.Extensions;
using BookTown.Application.DTOs.Common;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookTown.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseController : ControllerBase
{
    protected string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
    protected string? CurrentUserEmail => User.FindFirstValue(ClaimTypes.Email);
    protected bool IsAdmin => User.IsInRole("Admin");
    protected bool IsEditor => User.IsInRole("Editor");

    protected IActionResult HandleResult<T>(ServiceResult<T> result, int createdStatusCode = 200)
    {
        if (!result.IsSuccess)
        {
            if (result.Errors.Any(e => e.Contains("bulunamadı")))
                return NotFound(ApiResponse<T>.Fail(result.Errors));
            return BadRequest(ApiResponse<T>.Fail(result.Errors));
        }

        if (createdStatusCode == 201)
            return StatusCode(201, ApiResponse<T>.Created(result.Data!));

        return Ok(ApiResponse<T>.Ok(result.Data!, result.Message));
    }

    protected IActionResult HandleResult(ServiceResult result)
    {
        if (!result.IsSuccess)
        {
            if (result.Errors.Any(e => e.Contains("bulunamadı")))
                return NotFound(ApiResponse.Fail(result.Errors));
            return BadRequest(ApiResponse.Fail(result.Errors));
        }
        return Ok(ApiResponse.Ok(result.Message));
    }
}
