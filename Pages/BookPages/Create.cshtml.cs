using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Haitas_Daniel_Lab2.Models;

namespace Haitas_Daniel_Lab2.Pages.BookPages;

public class CreateModel : BookCategoriesPageModel
{
    private readonly Haitas_Daniel_Lab2Context _context;

    public CreateModel(Haitas_Daniel_Lab2Context context)
    {
        _context = context;
    }

    // La deschiderea paginii: formular gol + checkbox-uri nebifate
    public IActionResult OnGet()
    {
        PopulateLists();

        var book = new Book();
        book.BookCategories = new List<BookCategory>();
        PopulateAssignedCategoryData(_context, book);

        return Page();
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    // La apăsarea butonului Create
    public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
    {
        // transformă fiecare categorie bifată într-o legătură BookCategory
        var bookCategories = new List<BookCategory>();
        if (selectedCategories != null)
        {
            foreach (var cat in selectedCategories)
            {
                bookCategories.Add(new BookCategory { CategoryID = int.Parse(cat) });
            }
        }
        Book.BookCategories = bookCategories;

        if (!ModelState.IsValid)
        {
            PopulateLists();
            PopulateAssignedCategoryData(_context, Book);
            return Page();
        }

        _context.Book.Add(Book);
        await _context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }

    private void PopulateLists()
    {
        ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName");
        ViewData["AuthorID"] = new SelectList(
            _context.Author.Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName }),
            "ID", "FullName");
    }
}