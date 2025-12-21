using TP2.Models;

namespace TP2.Repositories
{
    public interface IGenreRepository : IGenericRepository<Genre>
    {
        Task<IEnumerable<Genre>> GetAllWithMoviesAsync();
        Task<Genre?> GetByIdWithMoviesAsync(int id);
    }
}

