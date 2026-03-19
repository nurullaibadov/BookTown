using BookTown.Application.DTOs.User;
using BookTown.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookTown.API.Controllers;

/// <summary>
/// Sepet işlemleri
/// </summary>
[Tags("Cart")]
[Authorize]
public class CartController : BaseController
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>Sepeti getir</summary>
    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var result = await _cartService.GetCartAsync(CurrentUserId!);
        return HandleResult(result);
    }

    /// <summary>Sepete ürün ekle</summary>
    [HttpPost]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
    {
        var result = await _cartService.AddToCartAsync(CurrentUserId!, dto);
        return HandleResult(result);
    }

    /// <summary>Sepet ürün miktarını güncelle</summary>
    [HttpPut("{bookId:int}")]
    public async Task<IActionResult> UpdateQuantity(int bookId, [FromBody] UpdateCartQuantityRequest request)
    {
        var result = await _cartService.UpdateCartItemAsync(CurrentUserId!, bookId, request.Quantity);
        return HandleResult(result);
    }

    /// <summary>Sepetten ürün çıkar</summary>
    [HttpDelete("{bookId:int}")]
    public async Task<IActionResult> RemoveFromCart(int bookId)
    {
        var result = await _cartService.RemoveFromCartAsync(CurrentUserId!, bookId);
        return HandleResult(result);
    }

    /// <summary>Sepeti temizle</summary>
    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        var result = await _cartService.ClearCartAsync(CurrentUserId!);
        return HandleResult(result);
    }
}

public record UpdateCartQuantityRequest(int Quantity);
