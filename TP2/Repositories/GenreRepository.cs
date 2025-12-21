using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;

namespace TP2.Repositories
{
    public class GenreRepository : GenericRepository<Genre>, IGenreRepository
    {
        public GenreRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Genre>> GetAllWithMoviesAsync()
        {
            return await _dbSet
                .Include(g => g.Movies)
                .ToListAsync();
        }

        public async Task<Genre?> GetByIdWithMoviesAsync(int id)
        {
            return await _dbSet
                .Include(g => g.Movies)
                .FirstOrDefaultAsync(g => g.Id == id);
        }
    }
}

