using AutoMapper;
using BookTown.Application.DTOs.Common;
using BookTown.Application.DTOs.Order;
using BookTown.Application.DTOs.User;
using BookTown.Application.Interfaces.Repositories;
using BookTown.Application.Interfaces.Services;
using BookTown.Domain.Entities;
using BookTown.Domain.Enums;
using BookTown.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookTown.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IEmailService _emailService;
    private readonly UserManager<AppUser> _userManager;

    public OrderService(IUnitOfWork uow, IMapper mapper, IEmailService emailService, UserManager<AppUser> userManager)
    {
        _uow = uow; _mapper = mapper; _emailService = emailService; _userManager = userManager;
    }

    public async Task<ServiceResult<PagedResult<OrderListDto>>> GetAllOrdersAsync(OrderFilterDto filter)
    {
        var query = _uow.Orders.Query()
            .Include(o => o.OrderItems)
            .AsQueryable();

        if (filter.Status.HasValue) query = query.Where(o => o.Status == filter.Status);
        if (filter.PaymentStatus.HasValue) query = query.Where(o => o.PaymentStatus == filter.PaymentStatus);
        if (!string.IsNullOrWhiteSpace(filter.UserId)) query = query.Where(o => o.UserId == filter.UserId);
        if (filter.StartDate.HasValue) query = query.Where(o => o.CreatedAt >= filter.StartDate);
        if (filter.EndDate.HasValue) query = query.Where(o => o.CreatedAt <= filter.EndDate);

        query = query.OrderByDescending(o => o.CreatedAt);

        var total = await query.CountAsync();
        var orders = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        // Enrich with user info
        var dtos = new List<OrderListDto>();
        foreach (var order in orders)
        {
            var dto = _mapper.Map<OrderListDto>(order);
            var user = await _userManager.FindByIdAsync(order.UserId);
            dto.UserFullName = user?.FullName ?? string.Empty;
            dto.UserEmail = user?.Email ?? string.Empty;
            dtos.Add(dto);
        }

        return ServiceResult<PagedResult<OrderListDto>>.Success(new PagedResult<OrderListDto>
        {
            Items = dtos,
            TotalCount = total,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        });
    }

    public async Task<ServiceResult<OrderDetailDto>> GetOrderByIdAsync(int id)
    {
        var order = await _uow.Orders.GetOrderWithDetailsAsync(id);
        if (order == null)
            return ServiceResult<OrderDetailDto>.Failure("Sipariş bulunamadı.");

        var dto = _mapper.Map<OrderDetailDto>(order);
        var user = await _userManager.FindByIdAsync(order.UserId);
        dto.UserFullName = user?.FullName ?? string.Empty;
        dto.UserEmail = user?.Email ?? string.Empty;
        return ServiceResult<OrderDetailDto>.Success(dto);
    }

    public async Task<ServiceResult<IEnumerable<OrderListDto>>> GetMyOrdersAsync(string userId)
    {
        var orders = await _uow.Orders.GetOrdersByUserAsync(userId);
        var user = await _userManager.FindByIdAsync(userId);
        var dtos = orders.Select(o =>
        {
            var dto = _mapper.Map<OrderListDto>(o);
            dto.UserFullName = user?.FullName ?? string.Empty;
            dto.UserEmail = user?.Email ?? string.Empty;
            return dto;
        });
        return ServiceResult<IEnumerable<OrderListDto>>.Success(dtos);
    }

    public async Task<ServiceResult<OrderDetailDto>> CreateOrderAsync(string userId, CreateOrderDto dto)
    {
        await _uow.BeginTransactionAsync();
        try
        {
            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in dto.Items)
            {
                var book = await _uow.Books.GetByIdAsync(item.BookId);
                if (book == null)
                    return ServiceResult<OrderDetailDto>.Failure($"Kitap bulunamadı: ID {item.BookId}");
                if (book.StockQuantity < item.Quantity)
                    return ServiceResult<OrderDetailDto>.Failure($"'{book.Title}' için yeterli stok yok.");

                var unitPrice = book.DiscountPrice ?? book.Price;
                totalAmount += unitPrice * item.Quantity;
                book.StockQuantity -= item.Quantity;
                await _uow.Books.UpdateAsync(book);

                orderItems.Add(new OrderItem
                {
                    BookId = item.BookId,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice
                });
            }

            var shippingCost = totalAmount > 150 ? 0m : 19.99m;
            var orderNumber = $"BT{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
            var order = new Order
            {
                OrderNumber = orderNumber,
                UserId = userId,
                TotalAmount = totalAmount,
                ShippingAmount = shippingCost,
                FinalAmount = totalAmount + shippingCost,
                PaymentMethod = dto.PaymentMethod,
                ShippingAddress = dto.ShippingAddress,
                ShippingCity = dto.ShippingCity,
                ShippingCountry = dto.ShippingCountry,
                ShippingPostalCode = dto.ShippingPostalCode,
                Notes = dto.Notes,
                OrderItems = orderItems
            };

            await _uow.Orders.AddAsync(order);
            await _uow.Carts.ClearCartAsync(userId);
            await _uow.SaveChangesAsync();
            await _uow.CommitTransactionAsync();

            var appUser = await _userManager.FindByIdAsync(userId);
            if (appUser?.Email != null)
                await _emailService.SendOrderConfirmationEmailAsync(appUser.Email, orderNumber, order.FinalAmount);

            var result = await _uow.Orders.GetOrderWithDetailsAsync(order.Id);
            var resultDto = _mapper.Map<OrderDetailDto>(result!);
            resultDto.UserFullName = appUser?.FullName ?? string.Empty;
            resultDto.UserEmail = appUser?.Email ?? string.Empty;
            return ServiceResult<OrderDetailDto>.Success(resultDto, "Siparişiniz başarıyla oluşturuldu.");
        }
        catch (Exception ex)
        {
            await _uow.RollbackTransactionAsync();
            return ServiceResult<OrderDetailDto>.Failure($"Sipariş oluşturulurken hata oluştu: {ex.Message}");
        }
    }

    public async Task<ServiceResult<OrderDetailDto>> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto)
    {
        var order = await _uow.Orders.GetByIdAsync(id);
        if (order == null)
            return ServiceResult<OrderDetailDto>.Failure("Sipariş bulunamadı.");

        order.Status = dto.Status;
        if (dto.PaymentStatus.HasValue) order.PaymentStatus = dto.PaymentStatus.Value;
        if (!string.IsNullOrWhiteSpace(dto.TrackingNumber)) order.TrackingNumber = dto.TrackingNumber;
        if (dto.Status == OrderStatus.Shipped) order.ShippedAt = DateTime.UtcNow;
        if (dto.Status == OrderStatus.Delivered) order.DeliveredAt = DateTime.UtcNow;

        await _uow.Orders.UpdateAsync(order);
        await _uow.SaveChangesAsync();

        var result = await _uow.Orders.GetOrderWithDetailsAsync(id);
        var resultDto = _mapper.Map<OrderDetailDto>(result!);
        var user = await _userManager.FindByIdAsync(order.UserId);
        resultDto.UserFullName = user?.FullName ?? string.Empty;
        resultDto.UserEmail = user?.Email ?? string.Empty;
        return ServiceResult<OrderDetailDto>.Success(resultDto, "Sipariş durumu güncellendi.");
    }

    public async Task<ServiceResult> CancelOrderAsync(int id, string userId)
    {
        var order = await _uow.Orders.GetOrderWithDetailsAsync(id);
        if (order == null) return ServiceResult.Failure("Sipariş bulunamadı.");
        if (order.UserId != userId) return ServiceResult.Failure("Bu siparişi iptal etme yetkiniz yok.");
        if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Processing)
            return ServiceResult.Failure("Bu sipariş artık iptal edilemez.");

        order.Status = OrderStatus.Cancelled;
        foreach (var item in order.OrderItems)
        {
            var book = await _uow.Books.GetByIdAsync(item.BookId);
            if (book != null) { book.StockQuantity += item.Quantity; await _uow.Books.UpdateAsync(book); }
        }

        await _uow.Orders.UpdateAsync(order);
        await _uow.SaveChangesAsync();
        return ServiceResult.Success("Sipariş iptal edildi.");
    }
}

public class UserService : IUserService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IMapper _mapper;

    public UserService(UserManager<AppUser> userManager, IMapper mapper)
    {
        _userManager = userManager; _mapper = mapper;
    }

    public async Task<ServiceResult<PagedResult<UserListDto>>> GetAllUsersAsync(UserFilterDto filter)
    {
        var query = _userManager.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            query = query.Where(u => u.Email!.Contains(filter.SearchTerm) ||
                                     u.FirstName.Contains(filter.SearchTerm) ||
                                     u.LastName.Contains(filter.SearchTerm));
        if (filter.IsActive.HasValue)
            query = query.Where(u => u.IsActive == filter.IsActive);

        var total = await query.CountAsync();
        var users = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        var dtos = new List<UserListDto>();
        foreach (var user in users)
        {
            var dto = _mapper.Map<UserListDto>(user);
            dto.Roles = await _userManager.GetRolesAsync(user);
            dtos.Add(dto);
        }

        return ServiceResult<PagedResult<UserListDto>>.Success(new PagedResult<UserListDto>
        {
            Items = dtos, TotalCount = total, PageNumber = filter.PageNumber, PageSize = filter.PageSize
        });
    }

    public async Task<ServiceResult<UserDetailDto>> GetUserByIdAsync(string id)
    {
        var user = await _userManager.Users
            .Include(u => u.Orders)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
            return ServiceResult<UserDetailDto>.Failure("Kullanıcı bulunamadı.");

        var dto = _mapper.Map<UserDetailDto>(user);
        dto.Roles = await _userManager.GetRolesAsync(user);
        return ServiceResult<UserDetailDto>.Success(dto);
    }

    public async Task<ServiceResult<UserDetailDto>> GetProfileAsync(string userId)
        => await GetUserByIdAsync(userId);

    public async Task<ServiceResult<UserDetailDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return ServiceResult<UserDetailDto>.Failure("Kullanıcı bulunamadı.");

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.PhoneNumber = dto.PhoneNumber;
        user.ProfileImageUrl = dto.ProfileImageUrl;
        user.DateOfBirth = dto.DateOfBirth;
        user.Address = dto.Address;
        user.City = dto.City;
        user.Country = dto.Country;
        user.PostalCode = dto.PostalCode;
        user.UpdatedAt = DateTime.UtcNow;

        await _userManager.UpdateAsync(user);
        var result = _mapper.Map<UserDetailDto>(user);
        result.Roles = await _userManager.GetRolesAsync(user);
        return ServiceResult<UserDetailDto>.Success(result, "Profil güncellendi.");
    }

    public async Task<ServiceResult> ToggleUserStatusAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return ServiceResult.Failure("Kullanıcı bulunamadı.");
        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);
        return ServiceResult.Success(user.IsActive ? "Kullanıcı aktif edildi." : "Kullanıcı pasif edildi.");
    }

    public async Task<ServiceResult> AssignRoleAsync(string userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return ServiceResult.Failure("Kullanıcı bulunamadı.");
        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, role);
        return ServiceResult.Success($"Kullanıcıya {role} rolü atandı.");
    }
}

public class CartService : ICartService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CartService(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<ServiceResult<IEnumerable<CartItemDto>>> GetCartAsync(string userId)
    {
        var items = await _uow.Carts.GetCartByUserAsync(userId);
        return ServiceResult<IEnumerable<CartItemDto>>.Success(_mapper.Map<IEnumerable<CartItemDto>>(items));
    }

    public async Task<ServiceResult<CartItemDto>> AddToCartAsync(string userId, AddToCartDto dto)
    {
        var book = await _uow.Books.GetByIdAsync(dto.BookId);
        if (book == null) return ServiceResult<CartItemDto>.Failure("Kitap bulunamadı.");
        if (book.StockQuantity < dto.Quantity) return ServiceResult<CartItemDto>.Failure("Yeterli stok yok.");

        var existing = await _uow.Carts.GetCartItemAsync(userId, dto.BookId);
        if (existing != null)
        {
            existing.Quantity += dto.Quantity;
            await _uow.Carts.UpdateAsync(existing);
        }
        else
        {
            await _uow.Carts.AddAsync(new CartItem { UserId = userId, BookId = dto.BookId, Quantity = dto.Quantity });
        }
        await _uow.SaveChangesAsync();

        var allItems = await _uow.Carts.GetCartByUserAsync(userId);
        var target = allItems.FirstOrDefault(c => c.BookId == dto.BookId);
        return ServiceResult<CartItemDto>.Success(_mapper.Map<CartItemDto>(target!));
    }

    public async Task<ServiceResult<CartItemDto>> UpdateCartItemAsync(string userId, int bookId, int quantity)
    {
        var item = await _uow.Carts.GetCartItemAsync(userId, bookId);
        if (item == null) return ServiceResult<CartItemDto>.Failure("Sepet öğesi bulunamadı.");
        item.Quantity = quantity;
        await _uow.Carts.UpdateAsync(item);
        await _uow.SaveChangesAsync();
        var items = await _uow.Carts.GetCartByUserAsync(userId);
        return ServiceResult<CartItemDto>.Success(_mapper.Map<CartItemDto>(items.First(c => c.BookId == bookId)));
    }

    public async Task<ServiceResult> RemoveFromCartAsync(string userId, int bookId)
    {
        var item = await _uow.Carts.GetCartItemAsync(userId, bookId);
        if (item == null) return ServiceResult.Failure("Sepet öğesi bulunamadı.");
        await _uow.Carts.DeleteAsync(item);
        await _uow.SaveChangesAsync();
        return ServiceResult.Success("Ürün sepetten kaldırıldı.");
    }

    public async Task<ServiceResult> ClearCartAsync(string userId)
    {
        await _uow.Carts.ClearCartAsync(userId);
        await _uow.SaveChangesAsync();
        return ServiceResult.Success("Sepet temizlendi.");
    }
}

public class WishlistService : IWishlistService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public WishlistService(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<ServiceResult<IEnumerable<WishlistItemDto>>> GetWishlistAsync(string userId)
    {
        var items = await _uow.Wishlists.GetWishlistByUserAsync(userId);
        return ServiceResult<IEnumerable<WishlistItemDto>>.Success(_mapper.Map<IEnumerable<WishlistItemDto>>(items));
    }

    public async Task<ServiceResult> AddToWishlistAsync(string userId, int bookId)
    {
        if (await _uow.Wishlists.GetWishlistItemAsync(userId, bookId) != null)
            return ServiceResult.Failure("Bu kitap zaten istek listesinde.");
        if (await _uow.Books.GetByIdAsync(bookId) == null)
            return ServiceResult.Failure("Kitap bulunamadı.");
        await _uow.Wishlists.AddAsync(new WishlistItem { UserId = userId, BookId = bookId });
        await _uow.SaveChangesAsync();
        return ServiceResult.Success("Kitap istek listesine eklendi.");
    }

    public async Task<ServiceResult> RemoveFromWishlistAsync(string userId, int bookId)
    {
        var item = await _uow.Wishlists.GetWishlistItemAsync(userId, bookId);
        if (item == null) return ServiceResult.Failure("İstek listesi öğesi bulunamadı.");
        await _uow.Wishlists.DeleteAsync(item);
        await _uow.SaveChangesAsync();
        return ServiceResult.Success("Kitap istek listesinden kaldırıldı.");
    }
}

public class ReviewService : IReviewService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly UserManager<AppUser> _userManager;

    public ReviewService(IUnitOfWork uow, IMapper mapper, UserManager<AppUser> userManager)
    {
        _uow = uow; _mapper = mapper; _userManager = userManager;
    }

    public async Task<ServiceResult<IEnumerable<ReviewDto>>> GetBookReviewsAsync(int bookId)
    {
        var reviews = await _uow.Reviews.GetReviewsByBookAsync(bookId);
        var dtos = new List<ReviewDto>();
        foreach (var r in reviews)
        {
            var dto = _mapper.Map<ReviewDto>(r);
            var user = await _userManager.FindByIdAsync(r.UserId);
            dto.UserFullName = user?.FullName ?? "Anonim";
            dtos.Add(dto);
        }
        return ServiceResult<IEnumerable<ReviewDto>>.Success(dtos);
    }

    public async Task<ServiceResult<ReviewDto>> AddReviewAsync(string userId, CreateReviewDto dto)
    {
        if (await _uow.Books.GetByIdAsync(dto.BookId) == null)
            return ServiceResult<ReviewDto>.Failure("Kitap bulunamadı.");

        var review = new Review { BookId = dto.BookId, UserId = userId, Rating = dto.Rating, Comment = dto.Comment };
        await _uow.Reviews.AddAsync(review);
        await _uow.SaveChangesAsync();

        var allReviews = await _uow.Reviews.FindAsync(r => r.BookId == dto.BookId && r.IsApproved);
        if (allReviews.Any())
        {
            var book = await _uow.Books.GetByIdAsync(dto.BookId);
            if (book != null)
            {
                book.Rating = allReviews.Average(r => r.Rating);
                book.RatingCount = allReviews.Count();
                await _uow.Books.UpdateAsync(book);
                await _uow.SaveChangesAsync();
            }
        }

        var reviewDto = _mapper.Map<ReviewDto>(review);
        var appUser = await _userManager.FindByIdAsync(userId);
        reviewDto.UserFullName = appUser?.FullName ?? "Anonim";
        return ServiceResult<ReviewDto>.Success(reviewDto, "Yorumunuz onay için gönderildi.");
    }

    public async Task<ServiceResult> ApproveReviewAsync(int reviewId)
    {
        var review = await _uow.Reviews.GetByIdAsync(reviewId);
        if (review == null) return ServiceResult.Failure("Yorum bulunamadı.");
        review.IsApproved = true;
        await _uow.Reviews.UpdateAsync(review);
        await _uow.SaveChangesAsync();
        return ServiceResult.Success("Yorum onaylandı.");
    }

    public async Task<ServiceResult> DeleteReviewAsync(int reviewId)
    {
        var review = await _uow.Reviews.GetByIdAsync(reviewId);
        if (review == null) return ServiceResult.Failure("Yorum bulunamadı.");
        await _uow.Reviews.SoftDeleteAsync(reviewId);
        await _uow.SaveChangesAsync();
        return ServiceResult.Success("Yorum silindi.");
    }
}
