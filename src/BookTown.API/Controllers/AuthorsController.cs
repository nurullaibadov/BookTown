using BookTown.Application.DTOs.Author;
using BookTown.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookTown.API.Controllers;

/// <summary>
/// Yazar CRUD işlemleri
/// </summary>
[Tags("Authors")]
public class AuthorsController : BaseController
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    /// <summary>Tüm yazarlar</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _authorService.GetAllAuthorsAsync();
        return HandleResult(result);
    }

    /// <summary>Tek yazar detayı (kitaplarıyla birlikte)</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _authorService.GetAuthorByIdAsync(id);
        return HandleResult(result);
    }

    /// <summary>Yazar ekle – Admin veya Editör</summary>
    [HttpPost]
    [Authorize(Policy = "AdminOrEditor")]
    public async Task<IActionResult> Create([FromBody] CreateAuthorDto dto)
    {
        var result = await _authorService.CreateAuthorAsync(dto);
        return HandleResult(result, 201);
    }

    /// <summary>Yazar güncelle – Admin veya Editör</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOrEditor")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAuthorDto dto)
    {
        var result = await _authorService.UpdateAuthorAsync(id, dto);
        return HandleResult(result);
    }

    /// <summary>Yazar sil – Sadece Admin</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _authorService.DeleteAuthorAsync(id);
        return HandleResult(result);
    }
}
