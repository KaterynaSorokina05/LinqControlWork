using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Variant1_Library;

[Table("authors")]
public class Author
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("name")] public string Name { get; set; } = "";
    [Column("country")] public string Country { get; set; } = "";

    public ICollection<Book> Books { get; set; } = new List<Book>();
}

[Table("books")]
public class Book
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("title")] public string Title { get; set; } = "";
    [Column("author_id")] public int AuthorId { get; set; }
    [Column("year")] public short Year { get; set; }
    [Column("price")] public decimal Price { get; set; }
    [Column("genre")] public string Genre { get; set; } = "";

    [ForeignKey(nameof(AuthorId))] public Author Author { get; set; } = null!;
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}

[Table("loans")]
public class Loan
{
    [Key, Column("id")] public int Id { get; set; }
    [Column("book_id")] public int BookId { get; set; }
    [Column("reader")] public string Reader { get; set; } = "";
    [Column("loan_date")] public DateOnly LoanDate { get; set; }
    [Column("return_date")] public DateOnly? ReturnDate { get; set; }

    [ForeignKey(nameof(BookId))] public Book Book { get; set; } = null!;
}

public class LibraryContext : DbContext
{
    private readonly string _connectionString;

    public LibraryContext(string connectionString) => _connectionString = connectionString;

    public DbSet<Author> Authors { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Loan> Loans { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql(_connectionString);
}