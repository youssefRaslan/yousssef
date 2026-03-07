using yousssef.Data;
using yousssef.Repositories.Interfaces;

namespace yousssef.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IProfileRepository Profiles { get; }
        public IProjectRepository Projects { get; }
        public ISkillRepository Skills { get; }
        public ICertificateRepository Certificates { get; }
        public IEducationRepository Educations { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Profiles = new ProfileRepository(context);
            Projects = new ProjectRepository(context);
            Skills = new SkillRepository(context);
            Certificates = new CertificateRepository(context);
            Educations = new EducationRepository(context);
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
