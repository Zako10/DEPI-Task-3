namespace BookStore.DataLayer.Models;

public sealed class Category
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public ICollection<Book> Books { get; } = new List<Book>();
}
