using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using yousssef.Data;
using yousssef.Models;
using yousssef.Repositories.Interfaces;
using yousssef.Services.Interfaces;
using yousssef.ViewModels;

namespace yousssef.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProjectsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileUploadService _fileUploadService;
        private readonly ILogger<ProjectsController> _logger;
        private readonly ApplicationDbContext _context;

        public ProjectsController(
            IUnitOfWork unitOfWork,
            IFileUploadService fileUploadService,
            ILogger<ProjectsController> logger,
            ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _fileUploadService = fileUploadService;
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var projects = await _unitOfWork.Projects.GetProjectsWithImagesAsync();
            return View(projects);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var project = new Project
                {
                    Name = model.Name,
                    Description = model.Description,
                    Technologies = model.Technologies,
                    Category = model.Category,
                    GitHubLink = model.GitHubLink,
                    LiveDemoLink = model.LiveDemoLink,
                    DisplayOrder = model.DisplayOrder
                };

                await _unitOfWork.Projects.AddAsync(project);
                await _unitOfWork.SaveAsync();

                // Handle Image Uploads
                if (model.ImageFiles != null && model.ImageFiles.Any())
                {
                    var imagePaths = await _fileUploadService.UploadMultipleImagesAsync(model.ImageFiles, "projects");

                    for (int i = 0; i < imagePaths.Count; i++)
                    {
                        var projectImage = new ProjectImage
                        {
                            ProjectId = project.Id,
                            ImagePath = imagePaths[i],
                            IsPrimary = i == 0,
                            DisplayOrder = i
                        };
                        await _context.ProjectImages.AddAsync(projectImage);
                    }
                    await _unitOfWork.SaveAsync();
                }

                TempData["Success"] = "Project created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project");
                TempData["Error"] = "An error occurred while creating the project.";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var project = await _unitOfWork.Projects.GetProjectWithImagesAsync(id);

            if (project == null)
            {
                return NotFound();
            }

            var viewModel = new ProjectViewModel
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Technologies = project.Technologies,
                Category = project.Category,
                GitHubLink = project.GitHubLink,
                LiveDemoLink = project.LiveDemoLink,
                DisplayOrder = project.DisplayOrder,
                ExistingImages = project.Images.Select(i => i.ImagePath).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProjectViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var project = await _unitOfWork.Projects.GetProjectWithImagesAsync(model.Id);

                if (project == null)
                {
                    return NotFound();
                }

                project.Name = model.Name;
                project.Description = model.Description;
                project.Technologies = model.Technologies;
                project.Category = model.Category;
                project.GitHubLink = model.GitHubLink;
                project.LiveDemoLink = model.LiveDemoLink;
                project.DisplayOrder = model.DisplayOrder;
                project.UpdatedAt = DateTime.UtcNow;

                // Handle new image uploads
                if (model.ImageFiles != null && model.ImageFiles.Any())
                {
                    var imagePaths = await _fileUploadService.UploadMultipleImagesAsync(model.ImageFiles, "projects");

                    int currentMaxOrder = project.Images.Any() ? project.Images.Max(i => i.DisplayOrder) : -1;

                    for (int i = 0; i < imagePaths.Count; i++)
                    {
                        var projectImage = new ProjectImage
                        {
                            ProjectId = project.Id,
                            ImagePath = imagePaths[i],
                            IsPrimary = !project.Images.Any() && i == 0,
                            DisplayOrder = currentMaxOrder + i + 1
                        };
                        project.Images.Add(projectImage);
                    }
                }

                _unitOfWork.Projects.Update(project);
                await _unitOfWork.SaveAsync();

                TempData["Success"] = "Project updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project");
                TempData["Error"] = "An error occurred while updating the project.";
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var project = await _unitOfWork.Projects.GetProjectWithImagesAsync(id);

                if (project == null)
                {
                    return Json(new { success = false, message = "Project not found." });
                }

                // Delete all associated images
                foreach (var image in project.Images)
                {
                    _fileUploadService.DeleteFile(image.ImagePath);
                }

                _unitOfWork.Projects.Delete(project);
                await _unitOfWork.SaveAsync();

                return Json(new { success = true, message = "Project deleted successfully!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting project");
                return Json(new { success = false, message = "An error occurred while deleting the project." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteImage(int imageId)
        {
            try
            {
                var image = await _context.ProjectImages.FindAsync(imageId);

                if (image == null)
                {
                    return Json(new { success = false, message = "Image not found." });
                }

                _fileUploadService.DeleteFile(image.ImagePath);
                _context.ProjectImages.Remove(image);
                await _unitOfWork.SaveAsync();

                return Json(new { success = true, message = "Image deleted successfully!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image");
                return Json(new { success = false, message = "An error occurred while deleting the image." });
            }
        }
    }
}
