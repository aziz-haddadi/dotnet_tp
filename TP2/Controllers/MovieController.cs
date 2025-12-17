using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP2.Models;
using TP2.Data;
using Microsoft.EntityFrameworkCore;

namespace TP2.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MovieController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Movie/Create
        public IActionResult Create()
        {
            ViewBag.Genres = new SelectList(_context.Genres, "Id", "GenreName");
            return View(new MovieVM());
        }

        // POST: Movie/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MovieVM model, IFormFile photo)
        {
            if (photo == null)
            {
                ViewBag.Genres = new SelectList(_context.Genres, "Id", "GenreName", model.movie.GenreId);
                return Content("File not uploaded");
            }

            try
            {
                var path = Path.Combine(_webHostEnvironment.WebRootPath, "images", photo.FileName);

                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    photo.CopyTo(stream);
                }

                Movie movie = new Movie
                {
                    Name = model.movie.Name,
                    DateAjoutMovie = DateTime.Now,
                    ImageFile = photo.FileName,
                    GenreId = model.movie.GenreId,
                    Stock = model.movie.Stock
                };

                _context.Movies.Add(movie);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: Movie/Index
        public IActionResult Index()
        {
            var movies = _context.Movies
                .Include(m => m.Genre)
                .ToList();

            ViewData["CurrentPage"] = 1;
            ViewData["TotalPages"] = 1;

            // 1️⃣ Films Action + Stock > 0
            ViewBag.ActionMovies = movies
                .Where(m => m.Genre != null &&
                            m.Genre.GenreName == "Action" &&
                            m.Stock > 0)
                .ToList();

            // 2️⃣ Sorted movies
            ViewBag.SortedMovies = movies
                .OrderBy(m => m.DateAjoutMovie)
                .ThenBy(m => m.Name)
                .ToList();

            // 3️⃣ Count
            ViewBag.TotalMoviesCount = movies.Count;

            // 4️⃣ Subscribed customers
            ViewBag.SubscribedCustomers = _context.Customers
                .Include(c => c.MembershipType)
                .Where(c => c.IsSubscribed &&
                            c.MembershipType != null &&
                            c.MembershipType.DiscountRate > 10)
                .ToList();

        // 5️⃣ Group movies by genre (do NOT overwrite TopGenres)
            ViewBag.MovieWithGenres = _context.Genres
                .Include(g => g.Movies)
                .Where(g => g.Movies.Any())
                .Select(g => new
                {
                    GenreName = g.GenreName,
                    Movies = g.Movies.Select(m => m.Name).ToList()
                })
                .ToList();


            // 6️⃣ Top 3 genres
            ViewBag.TopGenres = _context.Genres
                .Include(g => g.Movies)
                .OrderByDescending(g => g.Movies.Count)
                .Take(3)
                .ToList();

            return View(movies);
        }

        // GET Delete
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.Id == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // POST Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var movie = _context.Movies.Find(id);

            if (movie == null)
                return NotFound();

            _context.Movies.Remove(movie);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        
        
        // GET: Movie/Details/5
        public IActionResult Details(int id)
        {
            var movie = _context.Movies
                .Include(m => m.Genre)
                .FirstOrDefault(m => m.Id == id);

            if (movie == null) return NotFound();

            return View(movie);
        }
    }
}
