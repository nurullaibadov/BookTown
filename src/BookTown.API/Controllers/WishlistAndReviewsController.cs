using BookTown.Application.DTOs.User;
using BookTown.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookTown.API.Controllers;

/// <summary>
/// İstek listesi işlemleri
/// </summary>
[Tags("Wishlist")]
[Authorize]
public class WishlistController : BaseController
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    /// <summary>İstek listesini getir</summary>
    [HttpGet]
    public async Task<IActionResult> GetWishlist()
    {
        var result = await _wishlistService.GetWishlistAsync(CurrentUserId!);
        return HandleResult(result);
    }

    /// <summary>İstek listesine kitap ekle</summary>
    [HttpPost("{bookId:int}")]
    public async Task<IActionResult> AddToWishlist(int bookId)
    {
        var result = await _wishlistService.AddToWishlistAsync(CurrentUserId!, bookId);
        return HandleResult(result);
    }

    /// <summary>İstek listesinden kitap çıkar</summary>
    [HttpDelete("{bookId:int}")]
    public async Task<IActionResult> RemoveFromWishlist(int bookId)
    {
        var result = await _wishlistService.RemoveFromWishlistAsync(CurrentUserId!, bookId);
        return HandleResult(result);
    }
}

/// <summary>
/// Kitap yorumları
/// </summary>
[Tags("Reviews")]
public class ReviewsController : BaseController
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    /// <summary>Kitabın yorumlarını getir</summary>
    [HttpGet("books/{bookId:int}/reviews")]
    public async Task<IActionResult> GetBookReviews(int bookId)
    {
        var result = await _reviewService.GetBookReviewsAsync(bookId);
        return HandleResult(result);
    }

    /// <summary>Yorum ekle – Giriş gerekli</summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddReview([FromBody] CreateReviewDto dto)
    {
        var result = await _reviewService.AddReviewAsync(CurrentUserId!, dto);
        return HandleResult(result, 201);
    }

    /// <summary>Bekleyen yorumlar – Admin</summary>
    [HttpGet("pending")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetPendingReviews()
    {
        // Servis üzerinden pending reviews dönülür (genişletilebilir)
        return Ok();
    }

    /// <summary>Yorumu onayla – Admin</summary>
    [HttpPatch("{id:int}/approve")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ApproveReview(int id)
    {
        var result = await _reviewService.ApproveReviewAsync(id);
        return HandleResult(result);
    }

    /// <summary>Yorum sil – Admin</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var result = await _reviewService.DeleteReviewAsync(id);
        return HandleResult(result);
    }
}
