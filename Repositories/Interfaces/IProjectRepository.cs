using yousssef.Models;

namespace yousssef.Repositories.Interfaces
{
    public interface IProjectRepository : IRepository<Project>
{
        Task<IEnumerable<Project>> GetProjectsWithImagesAsync();
        Task<Project?> GetProjectWithImagesAsync(int id);
        Task<IEnumerable<string>> GetCategoriesAsync();
        Task<IEnumerable<Project>> GetProjectsByCategoryAsync(string category);
    }
}
