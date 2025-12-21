using TP2.Models;

namespace TP2.Repositories
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        Task<IEnumerable<Movie>> GetAllWithGenreAsync();
        Task<Movie?> GetByIdWithGenreAsync(int id);
        Task<IEnumerable<Movie>> GetByGenreIdAsync(int genreId);
        Task<IEnumerable<Movie>> GetByStockRangeAsync(int minStock, int maxStock);
    }
}

