using BookStore.DataLayer.Data;
using BookStore.DataLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.DataLayer.Services;

public sealed class BookStoreQueries(BookStoreDbContext dbContext)
{
    public Task<List<BookWithDetailsDto>> ListBooksWithCategoryAndAuthorAsync()
    {
        return dbContext.Books
            .AsNoTracking()
            .Include(book => book.Category)
            .Include(book => book.Author)
            .OrderBy(book => book.Title)
            .Select(book => new BookWithDetailsDto(
                book.Id,
                book.Title,
                book.Price,
                book.Category == null ? "Uncategorized" : book.Category.Name,
                book.Author.Name))
            .ToListAsync();
    }

    public Task<List<BestSellingBookDto>> GetTopFiveBestSellingBooksAsync()
    {
        return dbContext.PurchaseItems
            .AsNoTracking()
            .GroupBy(item => new { item.BookId, item.Book.Title })
            .Select(group => new
            {
                group.Key.BookId,
                group.Key.Title,
                CopiesSold = group.Sum(item => item.Quantity)
            })
            .OrderByDescending(book => book.CopiesSold)
            .ThenBy(book => book.Title)
            .Take(5)
            .Select(book => new BestSellingBookDto(book.BookId, book.Title, book.CopiesSold))
            .ToListAsync();
    }

    public Task<List<CustomerPurchaseCountDto>> GetCustomersWithPurchaseCountsAsync()
    {
        return dbContext.Customers
            .AsNoTracking()
            .OrderBy(customer => customer.Name)
            .Select(customer => new CustomerPurchaseCountDto(
                customer.Id,
                customer.Name,
                customer.Purchases.Count))
            .ToListAsync();
    }

    public Task<List<CategoryBookCountDto>> GetCategoriesWithMoreThanFiveBooksAsync()
    {
        return dbContext.Categories
            .AsNoTracking()
            .Select(category => new
            {
                category.Id,
                category.Name,
                BookCount = category.Books.Count
            })
            .Where(category => category.BookCount > 5)
            .OrderBy(category => category.Name)
            .Select(category => new CategoryBookCountDto(category.Id, category.Name, category.BookCount))
            .ToListAsync();
    }

    public Task<List<BookPriceDto>> GetBooksCostingMoreThanAverageAsync()
    {
        return dbContext.Books
            .AsNoTracking()
            .Where(book => book.Price > dbContext.Books.Average(innerBook => innerBook.Price))
            .OrderByDescending(book => book.Price)
            .Select(book => new BookPriceDto(book.Id, book.Title, book.Price))
            .ToListAsync();
    }

    public Task<List<CustomerDto>> GetCustomersWithoutPurchasesAsync()
    {
        return dbContext.Customers
            .AsNoTracking()
            .Where(customer => !customer.Purchases.Any())
            .OrderBy(customer => customer.Name)
            .Select(customer => new CustomerDto(customer.Id, customer.Name, customer.Email))
            .ToListAsync();
    }

    public Task<List<MonthlyRevenueDto>> GetTotalRevenueGroupedByMonthAsync()
    {
        return dbContext.PurchaseItems
            .AsNoTracking()
            .GroupBy(item => new
            {
                item.Purchase.PurchasedAt.Year,
                item.Purchase.PurchasedAt.Month
            })
            .Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                Revenue = group.Sum(item => item.Quantity * item.UnitPrice)
            })
            .OrderBy(revenue => revenue.Year)
            .ThenBy(revenue => revenue.Month)
            .Select(revenue => new MonthlyRevenueDto(revenue.Year, revenue.Month, revenue.Revenue))
            .ToListAsync();
    }

    public Task<List<BookWithDetailsDto>> SearchBooksByTitleKeywordAsync(string keyword)
    {
        var normalizedKeyword = keyword.Trim();

        return dbContext.Books
            .AsNoTracking()
            .Include(book => book.Category)
            .Include(book => book.Author)
            .Where(book => EF.Functions.Like(book.Title, $"%{normalizedKeyword}%"))
            .OrderBy(book => book.Title)
            .Select(book => new BookWithDetailsDto(
                book.Id,
                book.Title,
                book.Price,
                book.Category == null ? "Uncategorized" : book.Category.Name,
                book.Author.Name))
            .ToListAsync();
    }

    public Task<List<BookWithDetailsDto>> GetBooksPageAsync(int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be 1 or greater.");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be 1 or greater.");
        }

        return dbContext.Books
            .AsNoTracking()
            .Include(book => book.Category)
            .Include(book => book.Author)
            .OrderBy(book => book.Title)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(book => new BookWithDetailsDto(
                book.Id,
                book.Title,
                book.Price,
                book.Category == null ? "Uncategorized" : book.Category.Name,
                book.Author.Name))
            .ToListAsync();
    }
}

public sealed class BookStoreCommands(BookStoreDbContext dbContext)
{
    public async Task<Book> AddBookAsync(string title, decimal price, int stockQuantity, int authorId, int? categoryId)
    {
        var book = new Book
        {
            Title = title,
            Price = price,
            StockQuantity = stockQuantity,
            AuthorId = authorId,
            CategoryId = categoryId
        };

        dbContext.Books.Add(book);
        await dbContext.SaveChangesAsync();

        return book;
    }

    public async Task UpdateBookPriceAsync(int bookId, decimal newPrice)
    {
        var book = await dbContext.Books.FindAsync(bookId)
            ?? throw new InvalidOperationException($"Book with id {bookId} was not found.");

        book.Price = newPrice;
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteBookAsync(int bookId)
    {
        var book = await dbContext.Books.FindAsync(bookId)
            ?? throw new InvalidOperationException($"Book with id {bookId} was not found.");

        dbContext.Books.Remove(book);
        await dbContext.SaveChangesAsync();
    }
}

public sealed record BookWithDetailsDto(int Id, string Title, decimal Price, string CategoryName, string AuthorName);

public sealed record BestSellingBookDto(int Id, string Title, int CopiesSold);

public sealed record CustomerPurchaseCountDto(int Id, string Name, int PurchaseCount);

public sealed record CategoryBookCountDto(int Id, string Name, int BookCount);

public sealed record BookPriceDto(int Id, string Title, decimal Price);

public sealed record CustomerDto(int Id, string Name, string Email);

public sealed record MonthlyRevenueDto(int Year, int Month, decimal Revenue);
