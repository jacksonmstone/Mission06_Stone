using Microsoft.AspNetCore.Mvc;
using Mission06_Stone.Models;

namespace Mission06_Stone.Controllers;

public class MovieController : Controller
{
    private readonly MovieCollectionContext _context;

    public MovieController(MovieCollectionContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(Movie response)
    {
        if (!ModelState.IsValid)
        {
            return View(response);
        }

        _context.Movies.Add(response);
        _context.SaveChanges();

        return View("Confirmation", response);
    }

    [HttpGet]
    public IActionResult Collection()
    {
        var movies = _context.Movies
            .OrderBy(m => m.Title)
            .ToList();

        return View(movies);
    }
}
