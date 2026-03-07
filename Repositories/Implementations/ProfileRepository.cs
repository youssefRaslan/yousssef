using Microsoft.EntityFrameworkCore;
using yousssef.Data;
using yousssef.Models;
using yousssef.Repositories.Interfaces;

namespace yousssef.Repositories.Implementations
{
    public class ProfileRepository : Repository<Profile>, IProfileRepository
    {
        public ProfileRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Profile?> GetProfileWithDetailsAsync()
        {
            return await _dbSet.FirstOrDefaultAsync();
        }
    }
}
