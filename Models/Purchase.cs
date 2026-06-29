namespace BookStore.DataLayer.Models;

public sealed class Purchase
{
    public int Id { get; set; }

    public DateTime PurchasedAt { get; set; }

    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public ICollection<PurchaseItem> Items { get; } = new List<PurchaseItem>();
}
