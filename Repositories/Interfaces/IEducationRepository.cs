using yousssef.Models;

namespace yousssef.Repositories.Interfaces
{
    public interface IEducationRepository : IRepository<Education>
    {
        Task<IEnumerable<Education>> GetEducationsOrderedAsync();
    }
}
