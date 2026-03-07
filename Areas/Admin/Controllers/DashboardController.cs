using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using yousssef.Repositories.Interfaces;
using yousssef.ViewModels;

namespace yousssef.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel
            {
                TotalProjects = await _unitOfWork.Projects.CountAsync(),
                TotalSkills = await _unitOfWork.Skills.CountAsync(),
                TotalCertificates = await _unitOfWork.Certificates.CountAsync(),
                TotalEducation = await _unitOfWork.Educations.CountAsync(),
                HasProfile = (await _unitOfWork.Profiles.GetAllAsync()).Any(),
                RecentProjects = (await _unitOfWork.Projects.GetProjectsWithImagesAsync())
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(5)
                    .ToList()
            };

            return View(viewModel);
        }
    }
}
