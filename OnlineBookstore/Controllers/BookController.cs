using Microsoft.AspNetCore.Mvc;
using OnlineBookstore.Data;
using System.Linq;

namespace OnlineBookstore.Controllers;

public class BookController : Controller
{
    private readonly ApplicationDbContext _context;

    public BookController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Search(string keyword)
    {
        var books = _context.Books
            .Where(b => b.Title.Contains(keyword) || b.Author.Contains(keyword))
            .ToList();

        return View(books);
    }
}
