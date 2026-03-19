using BookTown.Application.DTOs.Auth;
using BookTown.Application.DTOs.Book;
using BookTown.Application.DTOs.Category;
using BookTown.Application.DTOs.Author;
using FluentValidation;

namespace BookTown.Application.Validators;

public class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50).WithMessage("Ad boş olamaz ve 50 karakteri geçemez.");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50).WithMessage("Soyad boş olamaz ve 50 karakteri geçemez.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");
        RuleFor(x => x.UserName).NotEmpty().MinimumLength(3).MaximumLength(30).WithMessage("Kullanıcı adı 3-30 karakter olmalıdır.");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.");
        RuleFor(x => x.ConfirmPassword).Equal(x => x.Password).WithMessage("Şifreler eşleşmiyor.");
    }
}

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Şifre boş olamaz.");
    }
}

public class ForgotPasswordValidator : AbstractValidator<ForgotPasswordDto>
{
    public ForgotPasswordValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");
    }
}

public class ResetPasswordValidator : AbstractValidator<ResetPasswordDto>
{
    public ResetPasswordValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Token).NotEmpty().WithMessage("Token boş olamaz.");
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.");
        RuleFor(x => x.ConfirmPassword).Equal(x => x.NewPassword).WithMessage("Şifreler eşleşmiyor.");
    }
}

public class CreateBookValidator : AbstractValidator<CreateBookDto>
{
    public CreateBookValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200).WithMessage("Kitap adı boş olamaz.");
        RuleFor(x => x.ISBN).NotEmpty().Length(10, 17).WithMessage("Geçerli bir ISBN giriniz.");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0).WithMessage("Stok miktarı negatif olamaz.");
        RuleFor(x => x.PageCount).GreaterThan(0).WithMessage("Sayfa sayısı 0'dan büyük olmalıdır.");
        RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage("Kategori seçiniz.");
        RuleFor(x => x.AuthorId).GreaterThan(0).WithMessage("Yazar seçiniz.");
        RuleFor(x => x.Publisher).NotEmpty().MaximumLength(100).WithMessage("Yayıncı boş olamaz.");
    }
}

public class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100).WithMessage("Kategori adı boş olamaz.");
        RuleFor(x => x.Slug).NotEmpty().MaximumLength(100).Matches("^[a-z0-9-]+$")
            .WithMessage("Slug yalnızca küçük harf, rakam ve tire içerebilir.");
    }
}

public class CreateAuthorValidator : AbstractValidator<CreateAuthorDto>
{
    public CreateAuthorValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50).WithMessage("Ad boş olamaz.");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50).WithMessage("Soyad boş olamaz.");
    }
}
