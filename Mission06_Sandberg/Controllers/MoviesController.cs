using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission06_Sandberg.Models;

namespace Mission06_Sandberg.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieContext _context;

        // Inject the database context via dependency injection
        public MoviesController(MovieContext context)
        {
            _context = context;
        }

        // GET: Movies — retrieves and displays all movies from the database
        public async Task<IActionResult> Index()
        {
            var movies = _context.Movies.Include(m => m.Category);
            return View(await movies.ToListAsync());
        }

        // GET: Movies/Details/5 — displays full details for a single movie
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // GET: Movies/Create — loads the empty form for adding a new movie
        public IActionResult Create()
        {
            // Populate the category dropdown from the Categories table
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName");
            return View();
        }

        // POST: Movies/Create — saves a new movie to the database if the model is valid
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MovieId,CategoryId,Title,Year,Director,Rating,Edited,CopiedToPlex,LentTo,Notes")] Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // If validation fails, reload the dropdown and return the form with errors
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", movie.CategoryId);
            return View(movie);
        }

        // GET: Movies/Edit/5 — loads the edit form pre-populated with the selected movie's data
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            // Populate the category dropdown, pre-selecting the movie's current category
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", movie.CategoryId);
            return View(movie);
        }

        // POST: Movies/Edit/5 — saves the updated movie to the database if the model is valid
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MovieId,CategoryId,Title,Year,Director,Rating,Edited,CopiedToPlex,LentTo,Notes")] Movie movie)
        {
            if (id != movie.MovieId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    // If the movie no longer exists, return not found; otherwise re-throw
                    if (!MovieExists(movie.MovieId)) return NotFound();
                    else throw;
                }

                return RedirectToAction(nameof(Index));
            }

            // If validation fails, reload the dropdown and return the form with errors
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", movie.CategoryId);
            return View(movie);
        }

        // GET: Movies/Delete/5 — displays a confirmation page before deleting a movie
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // POST: Movies/Delete/5 — permanently removes the movie from the database
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null) _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Helper method to check if a movie exists in the database by ID
        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.MovieId == id);
        }
    }
}