namespace BookStore.DataLayer.Models;

public sealed class PurchaseItem
{
    public int Id { get; set; }

    public int PurchaseId { get; set; }

    public Purchase Purchase { get; set; } = null!;

    public int BookId { get; set; }

    public Book Book { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
