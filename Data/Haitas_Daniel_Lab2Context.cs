using Microsoft.EntityFrameworkCore;

public class Haitas_Daniel_Lab2Context(DbContextOptions<Haitas_Daniel_Lab2Context> options) : DbContext(options)
{
    public DbSet<Haitas_Daniel_Lab2.Models.Book> Book { get; set; } = default!;
    public DbSet<Haitas_Daniel_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    public DbSet<Haitas_Daniel_Lab2.Models.Author> Author { get; set; } = default!;
    public DbSet<Haitas_Daniel_Lab2.Models.Category> Category { get; set; } = default!;
    public DbSet<Haitas_Daniel_Lab2.Models.BookCategory> BookCategory { get; set; } = default!;
    public DbSet<Haitas_Daniel_Lab2.Models.Member> Member { get; set; } = default!;
    public DbSet<Haitas_Daniel_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
}
