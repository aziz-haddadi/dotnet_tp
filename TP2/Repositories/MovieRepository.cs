using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;

namespace TP2.Repositories
{
    public class MovieRepository : GenericRepository<Movie>, IMovieRepository
    {
        public MovieRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Movie>> GetAllWithGenreAsync()
        {
            return await _dbSet
                .Include(m => m.Genre)
                .ToListAsync();
        }

        public async Task<Movie?> GetByIdWithGenreAsync(int id)
        {
            return await _dbSet
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Movie>> GetByGenreIdAsync(int genreId)
        {
            return await _dbSet
                .Include(m => m.Genre)
                .Where(m => m.GenreId == genreId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetByStockRangeAsync(int minStock, int maxStock)
        {
            return await _dbSet
                .Include(m => m.Genre)
                .Where(m => m.Stock >= minStock && m.Stock <= maxStock)
                .ToListAsync();
        }
    }
}

