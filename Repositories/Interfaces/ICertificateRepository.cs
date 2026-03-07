using yousssef.Models;

namespace yousssef.Repositories.Interfaces
{
    public interface ICertificateRepository : IRepository<Certificate>
    {
        Task<IEnumerable<Certificate>> GetCertificatesOrderedAsync();
    }
}
