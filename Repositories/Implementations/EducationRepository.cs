using Microsoft.EntityFrameworkCore;
using yousssef.Data;
using yousssef.Models;
using yousssef.Repositories.Interfaces;

namespace yousssef.Repositories.Implementations
{
    public class EducationRepository : Repository<Education>, IEducationRepository
    {
        public EducationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Education>> GetEducationsOrderedAsync()
        {
            return await _dbSet
                .OrderByDescending(e => e.EndYear)
                .ThenBy(e => e.DisplayOrder)
                .ToListAsync();
        }
    }
}
