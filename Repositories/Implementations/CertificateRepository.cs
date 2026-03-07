using Microsoft.EntityFrameworkCore;
using yousssef.Data;
using yousssef.Models;
using yousssef.Repositories.Interfaces;

namespace yousssef.Repositories.Implementations
{
    public class CertificateRepository : Repository<Certificate>, ICertificateRepository
    {
        public CertificateRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Certificate>> GetCertificatesOrderedAsync()
        {
            return await _dbSet
                .OrderByDescending(c => c.IssueDate)
                .ThenBy(c => c.DisplayOrder)
                .ToListAsync();
        }
    }
}
