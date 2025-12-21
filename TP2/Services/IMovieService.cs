using TP2.Models;

namespace TP2.Services
{
    public interface IMovieService
    {
        // Basic CRUD operations
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(int id);
        Task<Movie> CreateMovieAsync(Movie movie);
        Task<Movie> UpdateMovieAsync(Movie movie);
        Task<bool> DeleteMovieAsync(int id);
        Task<IEnumerable<Genre>> GetAllGenresAsync();

        // LINQ Queries
        // 1. List all movies with genre "Action" and stock > 0
        Task<IEnumerable<Movie>> GetActionMoviesWithStockAsync();

        // 2. List all movies ordered by release date then alphabetically
        Task<IEnumerable<Movie>> GetMoviesOrderedByDateAndNameAsync();

        // 3. Count total movies
        Task<int> GetTotalMoviesCountAsync();

        // 4. Find subscribed customers with membership discount > 10%
        Task<IEnumerable<Customer>> GetSubscribedCustomersWithHighDiscountAsync();

        // 5. Display movies with their genres using join
        Task<IEnumerable<object>> GetMoviesWithGenresAsync();

        // 6. Return top 3 most popular genres
        Task<IEnumerable<Genre>> GetTop3PopularGenresAsync();

        // Filtering methods
        Task<IEnumerable<Movie>> GetFilteredMoviesAsync(string? name, int? genreId, int? minStock, int? maxStock);
    }
}

