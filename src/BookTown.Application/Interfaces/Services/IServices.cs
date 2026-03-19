using BookTown.Application.DTOs.Auth;
using BookTown.Application.DTOs.Book;
using BookTown.Application.DTOs.Category;
using BookTown.Application.DTOs.Author;
using BookTown.Application.DTOs.Order;
using BookTown.Application.DTOs.User;
using BookTown.Application.DTOs.Common;

namespace BookTown.Application.Interfaces.Services;

public interface IAuthService
{
    Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto);
    Task<ServiceResult<AuthResponseDto>> RefreshTokenAsync(RefreshTokenDto dto);
    Task<ServiceResult> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<ServiceResult> ResetPasswordAsync(ResetPasswordDto dto);
    Task<ServiceResult> ChangePasswordAsync(string userId, ChangePasswordDto dto);
    Task<ServiceResult> LogoutAsync(string userId);
    Task<ServiceResult> ConfirmEmailAsync(string userId, string token);
}

public interface IBookService
{
    Task<ServiceResult<PagedResult<BookListDto>>> GetBooksAsync(BookFilterDto filter);
    Task<ServiceResult<BookDetailDto>> GetBookByIdAsync(int id);
    Task<ServiceResult<BookDetailDto>> CreateBookAsync(CreateBookDto dto);
    Task<ServiceResult<BookDetailDto>> UpdateBookAsync(int id, UpdateBookDto dto);
    Task<ServiceResult> DeleteBookAsync(int id);
    Task<ServiceResult<IEnumerable<BookListDto>>> SearchBooksAsync(string searchTerm);
    Task<ServiceResult<IEnumerable<BookListDto>>> GetFeaturedBooksAsync(int count = 10);
}

public interface ICategoryService
{
    Task<ServiceResult<IEnumerable<CategoryDto>>> GetAllCategoriesAsync();
    Task<ServiceResult<CategoryDto>> GetCategoryByIdAsync(int id);
    Task<ServiceResult<CategoryDto>> CreateCategoryAsync(CreateCategoryDto dto);
    Task<ServiceResult<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryDto dto);
    Task<ServiceResult> DeleteCategoryAsync(int id);
}

public interface IAuthorService
{
    Task<ServiceResult<IEnumerable<AuthorDto>>> GetAllAuthorsAsync();
    Task<ServiceResult<AuthorDto>> GetAuthorByIdAsync(int id);
    Task<ServiceResult<AuthorDto>> CreateAuthorAsync(CreateAuthorDto dto);
    Task<ServiceResult<AuthorDto>> UpdateAuthorAsync(int id, UpdateAuthorDto dto);
    Task<ServiceResult> DeleteAuthorAsync(int id);
}

public interface IOrderService
{
    Task<ServiceResult<PagedResult<OrderListDto>>> GetAllOrdersAsync(OrderFilterDto filter);
    Task<ServiceResult<OrderDetailDto>> GetOrderByIdAsync(int id);
    Task<ServiceResult<IEnumerable<OrderListDto>>> GetMyOrdersAsync(string userId);
    Task<ServiceResult<OrderDetailDto>> CreateOrderAsync(string userId, CreateOrderDto dto);
    Task<ServiceResult<OrderDetailDto>> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto);
    Task<ServiceResult> CancelOrderAsync(int id, string userId);
}

public interface IUserService
{
    Task<ServiceResult<PagedResult<UserListDto>>> GetAllUsersAsync(UserFilterDto filter);
    Task<ServiceResult<UserDetailDto>> GetUserByIdAsync(string id);
    Task<ServiceResult<UserDetailDto>> GetProfileAsync(string userId);
    Task<ServiceResult<UserDetailDto>> UpdateProfileAsync(string userId, UpdateProfileDto dto);
    Task<ServiceResult> ToggleUserStatusAsync(string id);
    Task<ServiceResult> AssignRoleAsync(string userId, string role);
}

public interface ICartService
{
    Task<ServiceResult<IEnumerable<CartItemDto>>> GetCartAsync(string userId);
    Task<ServiceResult<CartItemDto>> AddToCartAsync(string userId, AddToCartDto dto);
    Task<ServiceResult<CartItemDto>> UpdateCartItemAsync(string userId, int bookId, int quantity);
    Task<ServiceResult> RemoveFromCartAsync(string userId, int bookId);
    Task<ServiceResult> ClearCartAsync(string userId);
}

public interface IWishlistService
{
    Task<ServiceResult<IEnumerable<WishlistItemDto>>> GetWishlistAsync(string userId);
    Task<ServiceResult> AddToWishlistAsync(string userId, int bookId);
    Task<ServiceResult> RemoveFromWishlistAsync(string userId, int bookId);
}

public interface IReviewService
{
    Task<ServiceResult<IEnumerable<ReviewDto>>> GetBookReviewsAsync(int bookId);
    Task<ServiceResult<ReviewDto>> AddReviewAsync(string userId, CreateReviewDto dto);
    Task<ServiceResult> ApproveReviewAsync(int reviewId);
    Task<ServiceResult> DeleteReviewAsync(int reviewId);
}

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task SendPasswordResetEmailAsync(string to, string resetLink);
    Task SendEmailConfirmationAsync(string to, string confirmLink);
    Task SendOrderConfirmationEmailAsync(string to, string orderNumber, decimal totalAmount);
}
