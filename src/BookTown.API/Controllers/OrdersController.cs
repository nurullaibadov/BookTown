using BookTown.Application.DTOs.Order;
using BookTown.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookTown.API.Controllers;

/// <summary>
/// Sipariş yönetimi – kullanıcı ve admin işlemleri
/// </summary>
[Tags("Orders")]
[Authorize]
public class OrdersController : BaseController
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>Tüm siparişler (Admin) – filtreleme ve sayfalama</summary>
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetAll([FromQuery] OrderFilterDto filter)
    {
        var result = await _orderService.GetAllOrdersAsync(filter);
        return HandleResult(result);
    }

    /// <summary>Benim siparişlerim</summary>
    [HttpGet("my-orders")]
    public async Task<IActionResult> GetMyOrders()
    {
        var result = await _orderService.GetMyOrdersAsync(CurrentUserId!);
        return HandleResult(result);
    }

    /// <summary>Sipariş detayı</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _orderService.GetOrderByIdAsync(id);
        return HandleResult(result);
    }

    /// <summary>Yeni sipariş oluştur</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        var result = await _orderService.CreateOrderAsync(CurrentUserId!, dto);
        return HandleResult(result, 201);
    }

    /// <summary>Sipariş durumunu güncelle – Sadece Admin</summary>
    [HttpPatch("{id:int}/status")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        var result = await _orderService.UpdateOrderStatusAsync(id, dto);
        return HandleResult(result);
    }

    /// <summary>Sipariş iptal et</summary>
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _orderService.CancelOrderAsync(id, CurrentUserId!);
        return HandleResult(result);
    }
}
