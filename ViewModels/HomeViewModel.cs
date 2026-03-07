using yousssef.Models;

namespace yousssef.ViewModels
{
    public class HomeViewModel
    {
        public Profile? Profile { get; set; }
        public List<Project> Projects { get; set; } = new();
        public List<Skill> Skills { get; set; } = new();
        public List<Certificate> Certificates { get; set; } = new();
        public List<Education> Educations { get; set; } = new();
        public List<string> ProjectCategories { get; set; } = new();
        public List<string> SkillCategories { get; set; } = new();
    }
}
