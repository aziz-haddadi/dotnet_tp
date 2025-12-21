using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP2.Models;
using TP2.Data;
using TP2.Services;
using Microsoft.EntityFrameworkCore;

namespace TP2.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MovieController(IMovieService movieService, ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _movieService = movieService;
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Movie/Create
        public async Task<IActionResult> Create()
        {
            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "GenreName");
            return View(new MovieVM());
        }

        // POST: Movie/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieVM model, IFormFile photo)
        {
            if (photo == null)
            {
                var genres = await _movieService.GetAllGenresAsync();
                ViewBag.Genres = new SelectList(genres, "Id", "GenreName", model.movie.GenreId);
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

                await _movieService.CreateMovieAsync(movie);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: Movie/Index
        public async Task<IActionResult> Index(string? name, int? genreId, int? minStock, int? maxStock)
        {
            IEnumerable<Movie> movies;

            // Apply filters if any are provided
            if (!string.IsNullOrWhiteSpace(name) || genreId.HasValue || minStock.HasValue || maxStock.HasValue)
            {
                movies = await _movieService.GetFilteredMoviesAsync(name, genreId, minStock, maxStock);
            }
            else
            {
                movies = await _movieService.GetAllMoviesAsync();
            }

            ViewData["CurrentPage"] = 1;
            ViewData["TotalPages"] = 1;

            // 1️⃣ Films Action + Stock > 0
            ViewBag.ActionMovies = (await _movieService.GetActionMoviesWithStockAsync()).ToList();

            // 2️⃣ Sorted movies
            ViewBag.SortedMovies = (await _movieService.GetMoviesOrderedByDateAndNameAsync()).ToList();

            // 3️⃣ Count
            ViewBag.TotalMoviesCount = await _movieService.GetTotalMoviesCountAsync();

            // 4️⃣ Subscribed customers
            ViewBag.SubscribedCustomers = (await _movieService.GetSubscribedCustomersWithHighDiscountAsync()).ToList();

            // 5️⃣ Movies with genres using join
            ViewBag.MovieWithGenres = (await _movieService.GetMoviesWithGenresAsync()).ToList();

            // 6️⃣ Top 3 genres
            ViewBag.TopGenres = (await _movieService.GetTop3PopularGenresAsync()).ToList();

            // Populate filter dropdowns
            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "GenreName", genreId);
            ViewBag.FilterName = name;
            ViewBag.FilterMinStock = minStock;
            ViewBag.FilterMaxStock = maxStock;

            return View(movies);
        }

        // GET Delete
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // POST Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _movieService.DeleteMovieAsync(id);

            if (!result)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
        
        
        // GET: Movie/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // GET: Movie/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);

            if (movie == null)
                return NotFound();

            var genres = await _movieService.GetAllGenresAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "GenreName", movie.GenreId);
            
            var model = new MovieVM
            {
                movie = movie
            };

            return View(model);
        }

        // POST: Movie/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MovieVM model, IFormFile? photo)
        {
            if (id != model.movie.Id)
                return NotFound();

            // Validate that GenreId exists
            var genres = await _movieService.GetAllGenresAsync();
            var genreExists = genres.Any(g => g.Id == model.movie.GenreId);
            if (!genreExists)
            {
                ModelState.AddModelError("movie.GenreId", "The selected genre does not exist.");
                ViewBag.Genres = new SelectList(genres, "Id", "GenreName", model.movie.GenreId);
                return View(model);
            }

            try
            {
                var movie = await _movieService.GetMovieByIdAsync(id);
                if (movie == null)
                    return NotFound();

                // Update movie properties
                movie.Name = model.movie.Name;
                movie.GenreId = model.movie.GenreId;
                movie.Stock = model.movie.Stock;
                movie.DateAjoutMovie = model.movie.DateAjoutMovie ?? movie.DateAjoutMovie;

                // Update photo if provided
                if (photo != null && photo.Length > 0)
                {
                    var path = Path.Combine(_webHostEnvironment.WebRootPath, "images", photo.FileName);
                    using (FileStream stream = new FileStream(path, FileMode.Create))
                    {
                        photo.CopyTo(stream);
                    }
                    movie.ImageFile = photo.FileName;
                }

                await _movieService.UpdateMovieAsync(movie);

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                // Handle foreign key constraint errors
                ModelState.AddModelError("", "An error occurred while saving. Please check that all selected values are valid.");
                ViewBag.Genres = new SelectList(genres, "Id", "GenreName", model.movie.GenreId);
                return View(model);
            }
            catch (Exception)
            {
                ViewBag.Genres = new SelectList(genres, "Id", "GenreName", model.movie.GenreId);
                return View(model);
            }
        }
    }
}
