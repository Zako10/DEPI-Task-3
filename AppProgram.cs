using BookStore.DataLayer.Data;
using BookStore.DataLayer.Services;
using Microsoft.EntityFrameworkCore;

namespace BookStore.DataLayer;

public static class AppProgram
{
    public static async Task Main()
    {
        var options = new DbContextOptionsBuilder<BookStoreDbContext>()
            .UseSqlServer(ConnectionStringProvider.GetConnectionString())
            .Options;

        await using var dbContext = new BookStoreDbContext(options);
        await dbContext.Database.MigrateAsync();

        var queries = new BookStoreQueries(dbContext);

        await PrintAsync("Books with category and author", queries.ListBooksWithCategoryAndAuthorAsync(), book =>
            $"{book.Title} | {book.AuthorName} | {book.CategoryName} | {book.Price:C}");

        await PrintAsync("Top 5 best-selling books", queries.GetTopFiveBestSellingBooksAsync(), book =>
            $"{book.Title} | {book.CopiesSold} copies");

        await PrintAsync("Customers with purchase counts", queries.GetCustomersWithPurchaseCountsAsync(), customer =>
            $"{customer.Name} | {customer.PurchaseCount} purchase(s)");

        await PrintAsync("Categories with more than 5 books", queries.GetCategoriesWithMoreThanFiveBooksAsync(), category =>
            $"{category.Name} | {category.BookCount} books");

        await PrintAsync("Books above the average price", queries.GetBooksCostingMoreThanAverageAsync(), book =>
            $"{book.Title} | {book.Price:C}");

        await PrintAsync("Customers without purchases", queries.GetCustomersWithoutPurchasesAsync(), customer =>
            $"{customer.Name} | {customer.Email}");

        await PrintAsync("Monthly revenue", queries.GetTotalRevenueGroupedByMonthAsync(), revenue =>
            $"{revenue.Year}-{revenue.Month:00} | {revenue.Revenue:C}");

        await PrintAsync("Search: core", queries.SearchBooksByTitleKeywordAsync("core"), book =>
            $"{book.Title} | {book.AuthorName}");

        await PrintAsync("Books page 1, size 3", queries.GetBooksPageAsync(1, 3), book =>
            $"{book.Title} | {book.Price:C}");

        await DemonstrateCreateUpdateDeleteAsync(dbContext);
    }

    private static async Task PrintAsync<T>(string title, Task<List<T>> task, Func<T, string> format)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        Console.WriteLine(new string('-', title.Length));

        foreach (var item in await task)
        {
            Console.WriteLine(format(item));
        }
    }

    private static async Task DemonstrateCreateUpdateDeleteAsync(BookStoreDbContext dbContext)
    {
        var commands = new BookStoreCommands(dbContext);
        var book = await commands.AddBookAsync("Temporary EF Core Demo Book", 25m, 3, authorId: 1, categoryId: 1);

        await commands.UpdateBookPriceAsync(book.Id, 29.99m);
        await commands.DeleteBookAsync(book.Id);

        Console.WriteLine();
        Console.WriteLine("Create/update/delete demo completed.");
    }
}
