using Costea_Andreea_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Costea_Andreea_Lab2.Pages.BookPages;

public class IndexModel : PageModel
{
    private readonly Costea_Andreea_Lab2Context _context;

    public IndexModel(Costea_Andreea_Lab2Context context)
    {
        _context = context;
    }

    public IList<Book> Book { get; set; } = default!;

    public SelectList AuthorsList { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public int? SelectedAuthorID { get; set; }

    public async Task OnGetAsync()
    {
        AuthorsList = new SelectList(
            _context.Set<Authors>(), "ID", "FullName");

        var books = _context.Book
            .Include(b => b.Publisher)
            .Include(b => b.Authors)
            .AsQueryable();

        if (SelectedAuthorID.HasValue)
        {
            books = books.Where(b => b.AuthorsID == SelectedAuthorID);
        }

        Book = await books.ToListAsync();
    }
}
