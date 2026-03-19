using AutoMapper;
using BookTown.Application.DTOs.Author;
using BookTown.Application.DTOs.Book;
using BookTown.Application.DTOs.Category;
using BookTown.Application.DTOs.Common;
using BookTown.Application.Interfaces.Repositories;
using BookTown.Application.Interfaces.Services;
using BookTown.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookTown.Infrastructure.Services;

public class BookService : IBookService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public BookService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ServiceResult<PagedResult<BookListDto>>> GetBooksAsync(BookFilterDto filter)
    {
        var query = _uow.Books.Query()
            .Include(b => b.Category)
            .Include(b => b.Author)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            query = query.Where(b => b.Title.Contains(filter.SearchTerm) || b.Author.FirstName.Contains(filter.SearchTerm) || b.Author.LastName.Contains(filter.SearchTerm));
        if (filter.CategoryId.HasValue)
            query = query.Where(b => b.CategoryId == filter.CategoryId);
        if (filter.AuthorId.HasValue)
            query = query.Where(b => b.AuthorId == filter.AuthorId);
        if (filter.MinPrice.HasValue)
            query = query.Where(b => b.Price >= filter.MinPrice);
        if (filter.MaxPrice.HasValue)
            query = query.Where(b => b.Price <= filter.MaxPrice);
        if (filter.Status.HasValue)
            query = query.Where(b => b.Status == filter.Status);
        if (!string.IsNullOrWhiteSpace(filter.Language))
            query = query.Where(b => b.Language == filter.Language);

        query = filter.SortBy?.ToLower() switch
        {
            "price" => filter.SortDescending ? query.OrderByDescending(b => b.Price) : query.OrderBy(b => b.Price),
            "title" => filter.SortDescending ? query.OrderByDescending(b => b.Title) : query.OrderBy(b => b.Title),
            "rating" => filter.SortDescending ? query.OrderByDescending(b => b.Rating) : query.OrderBy(b => b.Rating),
            _ => query.OrderByDescending(b => b.CreatedAt)
        };

        var total = await query.CountAsync();
        var items = await query.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync();

        return ServiceResult<PagedResult<BookListDto>>.Success(new PagedResult<BookListDto>
        {
            Items = _mapper.Map<IEnumerable<BookListDto>>(items),
            TotalCount = total,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        });
    }

    public async Task<ServiceResult<BookDetailDto>> GetBookByIdAsync(int id)
    {
        var book = await _uow.Books.GetBookWithDetailsAsync(id);
        if (book == null)
            return ServiceResult<BookDetailDto>.Failure("Kitap bulunamadı.");
        return ServiceResult<BookDetailDto>.Success(_mapper.Map<BookDetailDto>(book));
    }

    public async Task<ServiceResult<BookDetailDto>> CreateBookAsync(CreateBookDto dto)
    {
        if (await _uow.Books.IsbnExistsAsync(dto.ISBN))
            return ServiceResult<BookDetailDto>.Failure("Bu ISBN numarası zaten kullanılıyor.");

        var book = _mapper.Map<Book>(dto);
        await _uow.Books.AddAsync(book);
        await _uow.SaveChangesAsync();

        var result = await _uow.Books.GetBookWithDetailsAsync(book.Id);
        return ServiceResult<BookDetailDto>.Success(_mapper.Map<BookDetailDto>(result!), "Kitap başarıyla eklendi.");
    }

    public async Task<ServiceResult<BookDetailDto>> UpdateBookAsync(int id, UpdateBookDto dto)
    {
        var book = await _uow.Books.GetByIdAsync(id);
        if (book == null)
            return ServiceResult<BookDetailDto>.Failure("Kitap bulunamadı.");

        if (await _uow.Books.IsbnExistsAsync(dto.ISBN, id))
            return ServiceResult<BookDetailDto>.Failure("Bu ISBN numarası zaten kullanılıyor.");

        _mapper.Map(dto, book);
        await _uow.Books.UpdateAsync(book);
        await _uow.SaveChangesAsync();

        var result = await _uow.Books.GetBookWithDetailsAsync(book.Id);
        return ServiceResult<BookDetailDto>.Success(_mapper.Map<BookDetailDto>(result!), "Kitap başarıyla güncellendi.");
    }

    public async Task<ServiceResult> DeleteBookAsync(int id)
    {
        var book = await _uow.Books.GetByIdAsync(id);
        if (book == null)
            return ServiceResult.Failure("Kitap bulunamadı.");
        await _uow.Books.SoftDeleteAsync(id);
        await _uow.SaveChangesAsync();
        return ServiceResult.Success("Kitap başarıyla silindi.");
    }

    public async Task<ServiceResult<IEnumerable<BookListDto>>> SearchBooksAsync(string searchTerm)
    {
        var books = await _uow.Books.SearchBooksAsync(searchTerm);
        return ServiceResult<IEnumerable<BookListDto>>.Success(_mapper.Map<IEnumerable<BookListDto>>(books));
    }

    public async Task<ServiceResult<IEnumerable<BookListDto>>> GetFeaturedBooksAsync(int count = 10)
    {
        var books = await _uow.Books.GetFeaturedBooksAsync(count);
        return ServiceResult<IEnumerable<BookListDto>>.Success(_mapper.Map<IEnumerable<BookListDto>>(books));
    }
}

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CategoryService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ServiceResult<IEnumerable<CategoryDto>>> GetAllCategoriesAsync()
    {
        var categories = await _uow.Categories.GetCategoriesWithBooksAsync();
        return ServiceResult<IEnumerable<CategoryDto>>.Success(_mapper.Map<IEnumerable<CategoryDto>>(categories));
    }

    public async Task<ServiceResult<CategoryDto>> GetCategoryByIdAsync(int id)
    {
        var category = await _uow.Categories.GetCategoryWithSubCategoriesAsync(id);
        if (category == null)
            return ServiceResult<CategoryDto>.Failure("Kategori bulunamadı.");
        return ServiceResult<CategoryDto>.Success(_mapper.Map<CategoryDto>(category));
    }

    public async Task<ServiceResult<CategoryDto>> CreateCategoryAsync(CreateCategoryDto dto)
    {
        if (await _uow.Categories.SlugExistsAsync(dto.Slug))
            return ServiceResult<CategoryDto>.Failure("Bu slug zaten kullanılıyor.");

        var category = _mapper.Map<Category>(dto);
        await _uow.Categories.AddAsync(category);
        await _uow.SaveChangesAsync();
        return ServiceResult<CategoryDto>.Success(_mapper.Map<CategoryDto>(category), "Kategori başarıyla eklendi.");
    }

    public async Task<ServiceResult<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _uow.Categories.GetByIdAsync(id);
        if (category == null)
            return ServiceResult<CategoryDto>.Failure("Kategori bulunamadı.");

        if (await _uow.Categories.SlugExistsAsync(dto.Slug, id))
            return ServiceResult<CategoryDto>.Failure("Bu slug zaten kullanılıyor.");

        _mapper.Map(dto, category);
        await _uow.Categories.UpdateAsync(category);
        await _uow.SaveChangesAsync();
        return ServiceResult<CategoryDto>.Success(_mapper.Map<CategoryDto>(category), "Kategori başarıyla güncellendi.");
    }

    public async Task<ServiceResult> DeleteCategoryAsync(int id)
    {
        var category = await _uow.Categories.GetByIdAsync(id);
        if (category == null)
            return ServiceResult.Failure("Kategori bulunamadı.");

        var hasBooks = await _uow.Books.AnyAsync(b => b.CategoryId == id);
        if (hasBooks)
            return ServiceResult.Failure("Bu kategoriye ait kitaplar mevcut. Önce kitapları silin veya başka kategoriye taşıyın.");

        await _uow.Categories.SoftDeleteAsync(id);
        await _uow.SaveChangesAsync();
        return ServiceResult.Success("Kategori başarıyla silindi.");
    }
}

public class AuthorService : IAuthorService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public AuthorService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ServiceResult<IEnumerable<AuthorDto>>> GetAllAuthorsAsync()
    {
        var authors = await _uow.Authors.GetAuthorsWithBooksAsync();
        return ServiceResult<IEnumerable<AuthorDto>>.Success(_mapper.Map<IEnumerable<AuthorDto>>(authors));
    }

    public async Task<ServiceResult<AuthorDto>> GetAuthorByIdAsync(int id)
    {
        var author = await _uow.Authors.GetAuthorWithBooksAsync(id);
        if (author == null)
            return ServiceResult<AuthorDto>.Failure("Yazar bulunamadı.");
        return ServiceResult<AuthorDto>.Success(_mapper.Map<AuthorDto>(author));
    }

    public async Task<ServiceResult<AuthorDto>> CreateAuthorAsync(CreateAuthorDto dto)
    {
        var author = _mapper.Map<Author>(dto);
        await _uow.Authors.AddAsync(author);
        await _uow.SaveChangesAsync();
        return ServiceResult<AuthorDto>.Success(_mapper.Map<AuthorDto>(author), "Yazar başarıyla eklendi.");
    }

    public async Task<ServiceResult<AuthorDto>> UpdateAuthorAsync(int id, UpdateAuthorDto dto)
    {
        var author = await _uow.Authors.GetByIdAsync(id);
        if (author == null)
            return ServiceResult<AuthorDto>.Failure("Yazar bulunamadı.");
        _mapper.Map(dto, author);
        await _uow.Authors.UpdateAsync(author);
        await _uow.SaveChangesAsync();
        return ServiceResult<AuthorDto>.Success(_mapper.Map<AuthorDto>(author), "Yazar başarıyla güncellendi.");
    }

    public async Task<ServiceResult> DeleteAuthorAsync(int id)
    {
        var author = await _uow.Authors.GetByIdAsync(id);
        if (author == null)
            return ServiceResult.Failure("Yazar bulunamadı.");

        var hasBooks = await _uow.Books.AnyAsync(b => b.AuthorId == id);
        if (hasBooks)
            return ServiceResult.Failure("Bu yazara ait kitaplar mevcut. Önce kitapları silin veya başka yazara taşıyın.");

        await _uow.Authors.SoftDeleteAsync(id);
        await _uow.SaveChangesAsync();
        return ServiceResult.Success("Yazar başarıyla silindi.");
    }
}
