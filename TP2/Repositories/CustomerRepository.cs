using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;

namespace TP2.Repositories
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Customer>> GetAllWithMembershipTypeAsync()
        {
            return await _dbSet
                .Include(c => c.MembershipType)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdWithMembershipTypeAsync(int id)
        {
            return await _dbSet
                .Include(c => c.MembershipType)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}

