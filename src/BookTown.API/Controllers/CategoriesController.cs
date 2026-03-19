using BookTown.Application.DTOs.Category;
using BookTown.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookTown.API.Controllers;

/// <summary>
/// Kategori CRUD işlemleri
/// </summary>
[Tags("Categories")]
public class CategoriesController : BaseController
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>Tüm kategoriler</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _categoryService.GetAllCategoriesAsync();
        return HandleResult(result);
    }

    /// <summary>Tek kategori detayı</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _categoryService.GetCategoryByIdAsync(id);
        return HandleResult(result);
    }

    /// <summary>Kategori ekle – Admin veya Editör</summary>
    [HttpPost]
    [Authorize(Policy = "AdminOrEditor")]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        var result = await _categoryService.CreateCategoryAsync(dto);
        return HandleResult(result, 201);
    }

    /// <summary>Kategori güncelle – Admin veya Editör</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOrEditor")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
    {
        var result = await _categoryService.UpdateCategoryAsync(id, dto);
        return HandleResult(result);
    }

    /// <summary>Kategori sil – Sadece Admin</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categoryService.DeleteCategoryAsync(id);
        return HandleResult(result);
    }
}
