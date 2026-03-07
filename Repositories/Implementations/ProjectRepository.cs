using Microsoft.EntityFrameworkCore;
using yousssef.Data;
using yousssef.Models;
using yousssef.Repositories.Interfaces;

namespace yousssef.Repositories.Implementations
{
    public class ProjectRepository : Repository<Project>, IProjectRepository
    {
        public ProjectRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Project>> GetProjectsWithImagesAsync()
        {
            return await _dbSet
                .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
                .OrderBy(p => p.DisplayOrder)
                .ToListAsync();
        }

        public async Task<Project?> GetProjectWithImagesAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            return await _dbSet
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetProjectsByCategoryAsync(string category)
        {
            return await _dbSet
                .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
                .Where(p => p.Category == category)
                .OrderBy(p => p.DisplayOrder)
                .ToListAsync();
        }
    }
}
