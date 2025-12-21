using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;
using TP2.Repositories;

namespace TP2.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ApplicationDbContext _context;

        public MovieService(
            IMovieRepository movieRepository,
            IGenreRepository genreRepository,
            ICustomerRepository customerRepository,
            ApplicationDbContext context)
        {
            _movieRepository = movieRepository;
            _genreRepository = genreRepository;
            _customerRepository = customerRepository;
            _context = context;
        }

        // Basic CRUD operations
        public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
        {
            return await _movieRepository.GetAllWithGenreAsync();
        }

        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _movieRepository.GetByIdWithGenreAsync(id);
        }

        public async Task<Movie> CreateMovieAsync(Movie movie)
        {
            return await _movieRepository.AddAsync(movie);
        }

        public async Task<Movie> UpdateMovieAsync(Movie movie)
        {
            await _movieRepository.UpdateAsync(movie);
            return movie;
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            return await _movieRepository.DeleteByIdAsync(id);
        }

        public async Task<IEnumerable<Genre>> GetAllGenresAsync()
        {
            return await _genreRepository.GetAllAsync();
        }

        // LINQ Queries

        // 1. List all movies with genre "Action" and stock > 0
        public async Task<IEnumerable<Movie>> GetActionMoviesWithStockAsync()
        {
            var allMovies = await _movieRepository.GetAllWithGenreAsync();
            return allMovies.Where(m => m.Genre != null &&
                                       m.Genre.GenreName == "Action" &&
                                       m.Stock > 0);
        }

        // 2. List all movies ordered by release date then alphabetically
        public async Task<IEnumerable<Movie>> GetMoviesOrderedByDateAndNameAsync()
        {
            var movies = await _movieRepository.GetAllWithGenreAsync();
            return movies.OrderBy(m => m.DateAjoutMovie)
                         .ThenBy(m => m.Name)
                         .ToList();
        }

        // 3. Count total movies
        public async Task<int> GetTotalMoviesCountAsync()
        {
            return await _movieRepository.CountAsync();
        }

        // 4. Find subscribed customers with membership discount > 10%
        public async Task<IEnumerable<Customer>> GetSubscribedCustomersWithHighDiscountAsync()
        {
            var allCustomers = await _customerRepository.GetAllWithMembershipTypeAsync();
            return allCustomers.Where(c => c.IsSubscribed &&
                                          c.MembershipType != null &&
                                          c.MembershipType.DiscountRate > 10);
        }

        // 5. Display movies with their genres using join
        public async Task<IEnumerable<object>> GetMoviesWithGenresAsync()
        {
            var movies = await _movieRepository.GetAllWithGenreAsync();
            return movies.Select(m => new
            {
                MovieTitle = m.Name,
                GenreName = m.Genre != null ? m.Genre.GenreName : "Unknown"
            }).ToList();
        }

        // 6. Return top 3 most popular genres
        public async Task<IEnumerable<Genre>> GetTop3PopularGenresAsync()
        {
            var genres = await _genreRepository.GetAllWithMoviesAsync();
            return genres.OrderByDescending(g => g.Movies.Count)
                        .Take(3)
                        .ToList();
        }

        // Filtering method
        public async Task<IEnumerable<Movie>> GetFilteredMoviesAsync(string? name, int? genreId, int? minStock, int? maxStock)
        {
            var movies = await _movieRepository.GetAllWithGenreAsync();
            var query = movies.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(m => m.Name.Contains(name));
            }

            if (genreId.HasValue && genreId.Value > 0)
            {
                query = query.Where(m => m.GenreId == genreId.Value);
            }

            if (minStock.HasValue)
            {
                query = query.Where(m => m.Stock >= minStock.Value);
            }

            if (maxStock.HasValue)
            {
                query = query.Where(m => m.Stock <= maxStock.Value);
            }

            return query.ToList();
        }
    }
}

