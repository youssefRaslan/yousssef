using yousssef.Models;

namespace yousssef.Repositories.Interfaces
{
    public interface IProfileRepository : IRepository<Profile>
    {
        Task<Profile?> GetProfileWithDetailsAsync();
    }
}
