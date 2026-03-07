using yousssef.Models;

namespace yousssef.Repositories.Interfaces
{
    public interface ISkillRepository : IRepository<Skill>
    {
        Task<IEnumerable<Skill>> GetSkillsOrderedAsync();
        Task<IEnumerable<string>> GetCategoriesAsync();
    }
}
