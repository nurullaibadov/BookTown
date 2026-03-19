using BookTown.Application.DTOs.User;
using BookTown.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookTown.API.Controllers;

/// <summary>
/// Kullanıcı yönetimi – Admin paneli ve profil işlemleri
/// </summary>
[Tags("Users")]
[Authorize]
public class UsersController : BaseController
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>Tüm kullanıcılar – Sadece Admin</summary>
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetAll([FromQuery] UserFilterDto filter)
    {
        var result = await _userService.GetAllUsersAsync(filter);
        return HandleResult(result);
    }

    /// <summary>Kullanıcı detayı – Sadece Admin</summary>
    [HttpGet("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _userService.GetUserByIdAsync(id);
        return HandleResult(result);
    }

    /// <summary>Kendi profilimi getir</summary>
    [HttpGet("me")]
    public async Task<IActionResult> GetProfile()
    {
        var result = await _userService.GetProfileAsync(CurrentUserId!);
        return HandleResult(result);
    }

    /// <summary>Profil güncelle</summary>
    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var result = await _userService.UpdateProfileAsync(CurrentUserId!, dto);
        return HandleResult(result);
    }

    /// <summary>Kullanıcı aktif/pasif yap – Sadece Admin</summary>
    [HttpPatch("{id}/toggle-status")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ToggleStatus(string id)
    {
        var result = await _userService.ToggleUserStatusAsync(id);
        return HandleResult(result);
    }

    /// <summary>Kullanıcıya rol ata – Sadece Admin</summary>
    [HttpPatch("{id}/assign-role")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AssignRole(string id, [FromBody] AssignRoleRequest request)
    {
        var result = await _userService.AssignRoleAsync(id, request.Role);
        return HandleResult(result);
    }
}

public record AssignRoleRequest(string Role);
