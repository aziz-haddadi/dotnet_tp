using Microsoft.AspNetCore.Mvc;
using TP2.Data;
using TP2.Models;

namespace TP2.Controllers
{
    public class GenreController : Controller
    {
        private readonly ApplicationDbContext _db;

        public GenreController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Genre/Index
        public IActionResult Index(string? name)
        {
            var query = _db.Genres.AsQueryable();

            // Apply filter
            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(g => g.GenreName.Contains(name));
            }

            var genres = query.ToList();
            ViewBag.FilterName = name;
            return View(genres);
        }

        // GET: Genre/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Genre/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Genre genre)
        {
            if (ModelState.IsValid)
            {
                _db.Genres.Add(genre);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(genre);
        }

        // GET: Genre/Edit/{id}
        public IActionResult Edit(int id)
        {
            var genre = _db.Genres.Find(id);
            if (genre == null)
            {
                return NotFound();
            }
            return View(genre);
        }

        // POST: Genre/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Genre genre)
        {
            if (id != genre.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Genres.Update(genre);
                    _db.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            return View(genre);
        }

        // GET: Genre/Delete/{id}
        public IActionResult Delete(int id)
        {
            var genre = _db.Genres.Find(id);
            if (genre == null)
            {
                return NotFound();
            }
            return View(genre);
        }

        // POST: Genre/Delete/{id}
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var genre = _db.Genres.Find(id);
            if (genre != null)
            {
                _db.Genres.Remove(genre);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}