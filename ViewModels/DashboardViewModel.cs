using yousssef.Models;

namespace yousssef.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProjects { get; set; }
        public int TotalSkills { get; set; }
        public int TotalCertificates { get; set; }
        public int TotalEducation { get; set; }
        public bool HasProfile { get; set; }
        public List<Project> RecentProjects { get; set; } = new();
    }
}
