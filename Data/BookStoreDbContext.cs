using BookStore.DataLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.DataLayer.Data;

public sealed class BookStoreDbContext(DbContextOptions<BookStoreDbContext> options) : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Book> Books => Set<Book>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Purchase> Purchases => Set<Purchase>();

    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureAuthors(modelBuilder);
        ConfigureCategories(modelBuilder);
        ConfigureBooks(modelBuilder);
        ConfigureCustomers(modelBuilder);
        ConfigurePurchases(modelBuilder);
        ConfigurePurchaseItems(modelBuilder);
        SeedData(modelBuilder);
    }

    private static void ConfigureAuthors(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.Property(author => author.Name)
                .HasMaxLength(160)
                .IsRequired();

            entity.HasIndex(author => author.Name);
        });
    }

    private static void ConfigureCategories(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(category => category.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(category => category.Name)
                .IsUnique();
        });
    }

    private static void ConfigureBooks(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(book => book.Title)
                .HasMaxLength(220)
                .IsRequired();

            entity.Property(book => book.Price)
                .HasPrecision(18, 2);

            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Books_Price_NonNegative", "[Price] >= 0");
                table.HasCheckConstraint("CK_Books_StockQuantity_NonNegative", "[StockQuantity] >= 0");
            });

            entity.HasOne(book => book.Author)
                .WithMany(author => author.Books)
                .HasForeignKey(book => book.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(book => book.Category)
                .WithMany(category => category.Books)
                .HasForeignKey(book => book.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(book => book.Title);
        });
    }

    private static void ConfigureCustomers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(customer => customer.Name)
                .HasMaxLength(160)
                .IsRequired();

            entity.Property(customer => customer.Email)
                .HasMaxLength(320)
                .IsRequired();

            entity.HasIndex(customer => customer.Email)
                .IsUnique();
        });
    }

    private static void ConfigurePurchases(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.Property(purchase => purchase.PurchasedAt)
                .IsRequired();

            entity.HasOne(purchase => purchase.Customer)
                .WithMany(customer => customer.Purchases)
                .HasForeignKey(purchase => purchase.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigurePurchaseItems(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PurchaseItem>(entity =>
        {
            entity.Property(item => item.UnitPrice)
                .HasPrecision(18, 2);

            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_PurchaseItems_Quantity_Positive", "[Quantity] > 0");
                table.HasCheckConstraint("CK_PurchaseItems_UnitPrice_NonNegative", "[UnitPrice] >= 0");
            });

            entity.HasOne(item => item.Purchase)
                .WithMany(purchase => purchase.Items)
                .HasForeignKey(item => item.PurchaseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(item => item.Book)
                .WithMany(book => book.PurchaseItems)
                .HasForeignKey(item => item.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, Name = "Maya Hassan" },
            new Author { Id = 2, Name = "Jon Bell" },
            new Author { Id = 3, Name = "Sara Stone" },
            new Author { Id = 4, Name = "Omar Reed" });

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Software" },
            new Category { Id = 2, Name = "Business" },
            new Category { Id = 3, Name = "Fiction" });

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "C# Foundations", Price = 40m, StockQuantity = 12, AuthorId = 1, CategoryId = 1 },
            new Book { Id = 2, Title = "Entity Framework Core in Practice", Price = 55m, StockQuantity = 8, AuthorId = 1, CategoryId = 1 },
            new Book { Id = 3, Title = "LINQ Recipes", Price = 36m, StockQuantity = 15, AuthorId = 2, CategoryId = 1 },
            new Book { Id = 4, Title = "SQL Server Essentials", Price = 48m, StockQuantity = 10, AuthorId = 2, CategoryId = 1 },
            new Book { Id = 5, Title = "Clean Architecture Notes", Price = 62m, StockQuantity = 7, AuthorId = 3, CategoryId = 1 },
            new Book { Id = 6, Title = "Testing .NET Applications", Price = 44m, StockQuantity = 9, AuthorId = 4, CategoryId = 1 },
            new Book { Id = 7, Title = "Small Business Finance", Price = 28m, StockQuantity = 18, AuthorId = 3, CategoryId = 2 },
            new Book { Id = 8, Title = "The Quiet Library", Price = 18m, StockQuantity = 25, AuthorId = 4, CategoryId = 3 });

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Nour Ali", Email = "nour@example.com" },
            new Customer { Id = 2, Name = "Karim Saleh", Email = "karim@example.com" },
            new Customer { Id = 3, Name = "Laila Mostafa", Email = "laila@example.com" },
            new Customer { Id = 4, Name = "Hana Youssef", Email = "hana@example.com" });

        modelBuilder.Entity<Purchase>().HasData(
            new Purchase { Id = 1, CustomerId = 1, PurchasedAt = new DateTime(2026, 1, 14, 10, 30, 0, DateTimeKind.Utc) },
            new Purchase { Id = 2, CustomerId = 1, PurchasedAt = new DateTime(2026, 2, 2, 11, 15, 0, DateTimeKind.Utc) },
            new Purchase { Id = 3, CustomerId = 2, PurchasedAt = new DateTime(2026, 2, 18, 16, 45, 0, DateTimeKind.Utc) },
            new Purchase { Id = 4, CustomerId = 3, PurchasedAt = new DateTime(2026, 3, 5, 9, 0, 0, DateTimeKind.Utc) });

        modelBuilder.Entity<PurchaseItem>().HasData(
            new PurchaseItem { Id = 1, PurchaseId = 1, BookId = 1, Quantity = 2, UnitPrice = 40m },
            new PurchaseItem { Id = 2, PurchaseId = 1, BookId = 3, Quantity = 1, UnitPrice = 36m },
            new PurchaseItem { Id = 3, PurchaseId = 2, BookId = 2, Quantity = 3, UnitPrice = 55m },
            new PurchaseItem { Id = 4, PurchaseId = 2, BookId = 5, Quantity = 1, UnitPrice = 62m },
            new PurchaseItem { Id = 5, PurchaseId = 3, BookId = 2, Quantity = 1, UnitPrice = 55m },
            new PurchaseItem { Id = 6, PurchaseId = 3, BookId = 7, Quantity = 4, UnitPrice = 28m },
            new PurchaseItem { Id = 7, PurchaseId = 4, BookId = 8, Quantity = 5, UnitPrice = 18m },
            new PurchaseItem { Id = 8, PurchaseId = 4, BookId = 4, Quantity = 2, UnitPrice = 48m });
    }
}
