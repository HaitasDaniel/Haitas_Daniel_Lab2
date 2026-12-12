using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Haitas_Daniel_Lab2.Models;

namespace Haitas_Daniel_Lab2.Pages.BookPages;

public class IndexModel : PageModel
{
    private readonly Haitas_Daniel_Lab2Context _context;

    public IndexModel(Haitas_Daniel_Lab2Context context)
    {
        _context = context;
    }

    public IList<Book> Book { get; set; } = default!;
    public BookData BookD { get; set; } = default!;
    public int BookID { get; set; }
    public int CategoryID { get; set; }

    // ce sortare va face următorul click pe fiecare coloană
    public string TitleSort { get; set; }
    public string AuthorSort { get; set; }
    public string CurrentFilter { get; set; }   // ce s-a căutat, ca să rămână scris în căsuță

    public async Task OnGetAsync(int? id, int? categoryID, string sortOrder, string searchString)
    {
        BookD = new BookData();

        TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
        AuthorSort = sortOrder == "author" ? "author_desc" : "author";

        BookD.Books = await _context.Book
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b => b.BookCategories).ThenInclude(b => b.Category)
            .AsNoTracking()
            .ToListAsync();
        CurrentFilter = searchString;

        if (!String.IsNullOrEmpty(searchString))
        {
            BookD.Books = BookD.Books.Where(s =>
                s.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                || (s.Author != null &&
                    (s.Author.FirstName.Contains(searchString, StringComparison.OrdinalIgnoreCase)
                     || s.Author.LastName.Contains(searchString, StringComparison.OrdinalIgnoreCase))));
        }
        if (id != null)
        {
            BookID = id.Value;
            Book book = BookD.Books.Where(i => i.ID == id.Value).Single();
            BookD.Categories = book.BookCategories.Select(s => s.Category);
        }

        switch (sortOrder)
        {
            case "title_desc":
                BookD.Books = BookD.Books.OrderByDescending(s => s.Title);
                break;
            case "author_desc":
                BookD.Books = BookD.Books.OrderByDescending(s => s.Author != null ? s.Author.FullName : "");
                break;
            case "author":
                BookD.Books = BookD.Books.OrderBy(s => s.Author != null ? s.Author.FullName : "");
                break;
            default:
                BookD.Books = BookD.Books.OrderBy(s => s.Title);
                break;
        }
    }
}