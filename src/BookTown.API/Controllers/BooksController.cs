using BookTown.Application.DTOs.Book;
using BookTown.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookTown.API.Controllers;

/// <summary>
/// Kitap CRUD ve arama işlemleri
/// </summary>
[Tags("Books")]
public class BooksController : BaseController
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    /// <summary>Kitap listesi – filtreleme ve sayfalama destekli</summary>
    [HttpGet]
    public async Task<IActionResult> GetBooks([FromQuery] BookFilterDto filter)
    {
        var result = await _bookService.GetBooksAsync(filter);
        return HandleResult(result);
    }

    /// <summary>Tek kitap detayı</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetBook(int id)
    {
        var result = await _bookService.GetBookByIdAsync(id);
        return HandleResult(result);
    }

    /// <summary>Kitap ara</summary>
    [HttpGet("search")]
    public async Task<IActionResult> SearchBooks([FromQuery] string term)
    {
        var result = await _bookService.SearchBooksAsync(term);
        return HandleResult(result);
    }

    /// <summary>Öne çıkan kitaplar</summary>
    [HttpGet("featured")]
    public async Task<IActionResult> GetFeatured([FromQuery] int count = 10)
    {
        var result = await _bookService.GetFeaturedBooksAsync(count);
        return HandleResult(result);
    }

    /// <summary>Kitap ekle – Admin veya Editör</summary>
    [HttpPost]
    [Authorize(Policy = "AdminOrEditor")]
    public async Task<IActionResult> CreateBook([FromBody] CreateBookDto dto)
    {
        var result = await _bookService.CreateBookAsync(dto);
        return HandleResult(result, 201);
    }

    /// <summary>Kitap güncelle – Admin veya Editör</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOrEditor")]
    public async Task<IActionResult> UpdateBook(int id, [FromBody] UpdateBookDto dto)
    {
        var result = await _bookService.UpdateBookAsync(id, dto);
        return HandleResult(result);
    }

    /// <summary>Kitap sil (soft delete) – Sadece Admin</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var result = await _bookService.DeleteBookAsync(id);
        return HandleResult(result);
    }
}
