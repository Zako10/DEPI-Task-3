namespace BookStore.DataLayer.Models;

public sealed class Book
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public int AuthorId { get; set; }

    public Author Author { get; set; } = null!;

    public int? CategoryId { get; set; }

    public Category? Category { get; set; }

    public ICollection<PurchaseItem> PurchaseItems { get; } = new List<PurchaseItem>();
}
