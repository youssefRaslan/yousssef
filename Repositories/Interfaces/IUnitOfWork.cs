namespace yousssef.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProfileRepository Profiles { get; }
        IProjectRepository Projects { get; }
        ISkillRepository Skills { get; }
        ICertificateRepository Certificates { get; }
        IEducationRepository Educations { get; }
        Task<int> SaveAsync();
    }
}
